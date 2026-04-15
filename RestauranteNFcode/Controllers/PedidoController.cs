using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Data;
using RestauranteNFcode.Models;
using RestauranteNFcode.Services;
using RestauranteNFcode.ViewModels;

namespace RestauranteNFcode.Controllers;

[Route("pedidos")]
public class PedidoController(
    RestauranteDbContext context,
    IPedidoService pedidoService,
    IUsuarioService usuarioService) : Controller
{
    private static readonly string[] AplicativosParceiros = ["iFood", "Uber Eats", "Aiqfome"];
    private const decimal TaxaFixaDeliveryProprioPadrao = 7.00m;

    [HttpGet("meus")]
    public async Task<IActionResult> Meus(CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return RedirectToAction("Login", "Conta");
        }

        var pedidos = await context.Pedidos
            .AsNoTracking()
            .Where(pedido => pedido.UsuarioId == usuarioId.Value)
            .Include(pedido => pedido.ItensCardapio)
            .Include(pedido => pedido.ItensSnapshot)
            .OrderByDescending(pedido => pedido.CriadoEm)
            .ToListAsync(cancellationToken);

        return View(pedidos);
    }

    [HttpGet("novo")]
    public async Task<IActionResult> Novo(int? itemId, CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return RedirectToAction("Login", "Conta");
        }

        var viewModel = new CriarPedidoViewModel();
        if (itemId is int id)
        {
            var itemSelecionado = await context.ItensCardapio
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id && item.Ativo, cancellationToken);

            if (itemSelecionado is not null)
            {
                viewModel.PeriodoPedido = itemSelecionado.Periodo;
                viewModel.ItemIdsSelecionados.Add(itemSelecionado.Id);
            }
        }

        await PreencherDadosFormularioAsync(viewModel, usuarioId.Value, cancellationToken);
        return View(viewModel);
    }

    [HttpPost("novo")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Novo(CriarPedidoViewModel viewModel, CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return RedirectToAction("Login", "Conta");
        }

        var usuario = await usuarioService.ObterPorIdAsync(usuarioId.Value, cancellationToken);
        if (usuario is null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Conta");
        }

        var itensSelecionados = await context.ItensCardapio
            .Where(item => viewModel.ItemIdsSelecionados.Contains(item.Id) && item.Ativo)
            .ToListAsync(cancellationToken);

        var errosPeriodo = pedidoService.ValidarItensDoPeriodo(viewModel.PeriodoPedido, itensSelecionados);
        foreach (var erro in errosPeriodo)
        {
            ModelState.AddModelError(nameof(viewModel.ItemIdsSelecionados), erro);
        }

        var enderecosUsuarioIds = await context.Enderecos
            .AsNoTracking()
            .Where(endereco => endereco.UsuarioId == usuarioId.Value)
            .Select(endereco => endereco.Id)
            .ToListAsync(cancellationToken);

        var usuarioSemEndereco = enderecosUsuarioIds.Count == 0;
        var ehDeliveryProprio = viewModel.TipoAtendimento == TipoAtendimento.DeliveryProprio;
        var ehDeliveryApp = viewModel.TipoAtendimento == TipoAtendimento.DeliveryAplicativo;
        var atendimentoComEntrega = ehDeliveryProprio || ehDeliveryApp;
        var usarNovoEndereco = false;

        if (ehDeliveryProprio)
        {
            viewModel.TaxaFixaDeliveryProprio = TaxaFixaDeliveryProprioPadrao;
        }

        if (atendimentoComEntrega)
        {
            usarNovoEndereco = viewModel.UsarNovoEndereco || usuarioSemEndereco;
            viewModel.UsarNovoEndereco = usarNovoEndereco;

            if (usarNovoEndereco)
            {
                ValidarNovoEndereco(viewModel);
            }
            else if (viewModel.EnderecoId is null)
            {
                ModelState.AddModelError(nameof(viewModel.EnderecoId), "Selecione o endereco para entrega.");
            }
            else if (!enderecosUsuarioIds.Contains(viewModel.EnderecoId.Value))
            {
                ModelState.AddModelError(nameof(viewModel.EnderecoId), "O endereco selecionado nao pertence ao usuario logado.");
            }
        }

        if (ehDeliveryApp)
        {
            if (string.IsNullOrWhiteSpace(viewModel.NomeAplicativo))
            {
                ModelState.AddModelError(nameof(viewModel.NomeAplicativo), "Selecione o aplicativo parceiro.");
            }
            else if (!AplicativosParceiros.Contains(viewModel.NomeAplicativo.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(nameof(viewModel.NomeAplicativo), "Aplicativo parceiro invalido.");
            }
        }

        if (!ModelState.IsValid)
        {
            await PreencherDadosFormularioAsync(viewModel, usuarioId.Value, cancellationToken);
            return View(viewModel);
        }

        if (atendimentoComEntrega && usarNovoEndereco)
        {
            var novoEndereco = CriarEndereco(usuarioId.Value, viewModel, usuarioSemEndereco);
            context.Enderecos.Add(novoEndereco);
            await context.SaveChangesAsync(cancellationToken);
            viewModel.EnderecoId = novoEndereco.Id;
        }

        var itensSugestaoDoDiaIds = await ObterItensSugestaoDoDiaIdsAsync(viewModel.PeriodoPedido, cancellationToken);
        var atendimento = CriarAtendimento(viewModel);
        var itensSnapshot = pedidoService.CriarSnapshotsItens(itensSelecionados, viewModel.PeriodoPedido, itensSugestaoDoDiaIds);
        var subtotal = pedidoService.CalcularSubtotalComDesconto(itensSnapshot);
        var total = pedidoService.CalcularValorFinal(itensSnapshot, viewModel.PeriodoPedido, atendimento);

        var pedido = new Pedido
        {
            UsuarioId = usuarioId.Value,
            PeriodoPedido = viewModel.PeriodoPedido,
            Observacoes = viewModel.Observacoes,
            ItensCardapio = itensSelecionados,
            ItensSnapshot = itensSnapshot.ToList(),
            Atendimento = atendimento,
            ValorSubtotal = subtotal,
            ValorTaxaEntrega = Math.Round(total - subtotal, 2),
            ValorTotal = total
        };

        context.Pedidos.Add(pedido);
        await context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Confirmacao), new { id = pedido.Id });
    }

    [HttpPost("enderecos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarEndereco(CriarPedidoViewModel viewModel, CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return Unauthorized(new { sucesso = false, mensagem = "Sessao expirada. Faca login novamente." });
        }

        var erros = ObterErrosNovoEndereco(viewModel);
        if (erros.Count > 0)
        {
            return BadRequest(new { sucesso = false, mensagem = string.Join(" ", erros) });
        }

        var logradouro = (viewModel.NovoEnderecoLogradouro ?? string.Empty).Trim();
        var numero = (viewModel.NovoEnderecoNumero ?? string.Empty).Trim();
        var bairro = (viewModel.NovoEnderecoBairro ?? string.Empty).Trim();
        var cidade = (viewModel.NovoEnderecoCidade ?? string.Empty).Trim();
        var estado = (viewModel.NovoEnderecoEstado ?? string.Empty).Trim().ToUpperInvariant();
        var cep = (viewModel.NovoEnderecoCep ?? string.Empty).Trim();
        var complemento = string.IsNullOrWhiteSpace(viewModel.NovoEnderecoComplemento)
            ? null
            : viewModel.NovoEnderecoComplemento.Trim();

        var enderecoExistente = await context.Enderecos
            .AsNoTracking()
            .FirstOrDefaultAsync(endereco =>
                endereco.UsuarioId == usuarioId.Value &&
                endereco.Logradouro == logradouro &&
                endereco.Numero == numero &&
                endereco.Bairro == bairro &&
                endereco.Cidade == cidade &&
                endereco.Estado == estado &&
                endereco.Cep == cep &&
                endereco.Complemento == complemento,
                cancellationToken);

        if (enderecoExistente is not null)
        {
            return Json(new
            {
                sucesso = true,
                id = enderecoExistente.Id,
                enderecoCompleto = enderecoExistente.EnderecoCompleto,
                mensagem = "Endereco ja cadastrado e selecionado."
            });
        }

        var usuarioSemEndereco = !await context.Enderecos
            .AsNoTracking()
            .AnyAsync(endereco => endereco.UsuarioId == usuarioId.Value, cancellationToken);

        var novoEndereco = CriarEndereco(usuarioId.Value, viewModel, usuarioSemEndereco);
        context.Enderecos.Add(novoEndereco);
        await context.SaveChangesAsync(cancellationToken);

        return Json(new
        {
            sucesso = true,
            id = novoEndereco.Id,
            enderecoCompleto = novoEndereco.EnderecoCompleto,
            mensagem = "Endereco salvo com sucesso."
        });
    }

    [HttpGet("confirmacao/{id:int}")]
    public async Task<IActionResult> Confirmacao(int id, CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return RedirectToAction("Login", "Conta");
        }

        var pedido = await context.Pedidos
            .AsNoTracking()
            .Include(pedido => pedido.ItensCardapio)
            .Include(pedido => pedido.ItensSnapshot)
            .Include(pedido => pedido.Atendimento)
            .FirstOrDefaultAsync(
                pedido => pedido.Id == id && pedido.UsuarioId == usuarioId.Value,
                cancellationToken);

        if (pedido is null)
        {
            return NotFound();
        }

        if (pedido.Atendimento is AtendimentoDeliveryProprio deliveryProprio)
        {
            var endereco = await context.Enderecos
                .AsNoTracking()
                .FirstOrDefaultAsync(endereco => endereco.Id == deliveryProprio.EnderecoEntregaId, cancellationToken);

            ViewBag.EnderecoEntrega = endereco?.EnderecoCompleto;
        }
        else if (pedido.Atendimento is AtendimentoDeliveryAplicativo deliveryApp && deliveryApp.EnderecoEntregaAppId.HasValue)
        {
            var endereco = await context.Enderecos
                .AsNoTracking()
                .FirstOrDefaultAsync(endereco => endereco.Id == deliveryApp.EnderecoEntregaAppId.Value, cancellationToken);

            ViewBag.EnderecoEntrega = endereco?.EnderecoCompleto;
        }

        return View(pedido);
    }

    private async Task PreencherDadosFormularioAsync(CriarPedidoViewModel viewModel, int usuarioId, CancellationToken cancellationToken)
    {
        var itensDisponiveis = await context.ItensCardapio
            .AsNoTracking()
            .Where(item => item.Ativo)
            .OrderBy(item => item.Periodo)
            .ThenBy(item => item.Nome)
            .ToListAsync(cancellationToken);

        var sugestoesHoje = await context.SugestoesDoDia
            .AsNoTracking()
            .Where(sugestao => sugestao.DataReferencia == DateOnly.FromDateTime(DateTime.Today))
            .Select(sugestao => sugestao.ItemCardapioId)
            .ToListAsync(cancellationToken);

        var sugestoesHojeSet = sugestoesHoje.ToHashSet();
        foreach (var item in itensDisponiveis)
        {
            item.SugestaoDoChefe = sugestoesHojeSet.Contains(item.Id);
        }

        viewModel.ItensDisponiveis = itensDisponiveis;

        viewModel.EnderecosUsuario = await context.Enderecos
            .AsNoTracking()
            .Where(endereco => endereco.UsuarioId == usuarioId)
            .OrderByDescending(endereco => endereco.Principal)
            .ThenBy(endereco => endereco.Logradouro)
            .ToListAsync(cancellationToken);

        var atendimentoComEntrega = viewModel.TipoAtendimento is TipoAtendimento.DeliveryProprio or TipoAtendimento.DeliveryAplicativo;
        if (atendimentoComEntrega && !viewModel.EnderecosUsuario.Any())
        {
            viewModel.UsarNovoEndereco = true;
        }

        viewModel.AplicativosParceiros = AplicativosParceiros;
        viewModel.TaxaFixaDeliveryProprio = TaxaFixaDeliveryProprioPadrao;

        if (viewModel.TipoAtendimento == TipoAtendimento.DeliveryAplicativo && string.IsNullOrWhiteSpace(viewModel.NomeAplicativo))
        {
            viewModel.NomeAplicativo = AplicativosParceiros[0];
        }
    }

    private async Task<HashSet<int>> ObterItensSugestaoDoDiaIdsAsync(Periodo periodo, CancellationToken cancellationToken)
    {
        var dataRef = DateOnly.FromDateTime(DateTime.Today);
        var itensIds = await context.SugestoesDoDia
            .AsNoTracking()
            .Where(sugestao => sugestao.DataReferencia == dataRef && sugestao.Periodo == periodo)
            .Select(sugestao => sugestao.ItemCardapioId)
            .ToListAsync(cancellationToken);

        return itensIds.ToHashSet();
    }

    private void ValidarNovoEndereco(CriarPedidoViewModel viewModel)
    {
        foreach (var erro in ObterErrosNovoEndereco(viewModel))
        {
            ModelState.AddModelError(erro.Campo, erro.Mensagem);
        }
    }

    private static Endereco CriarEndereco(int usuarioId, CriarPedidoViewModel viewModel, bool principal)
    {
        return new Endereco
        {
            UsuarioId = usuarioId,
            Logradouro = (viewModel.NovoEnderecoLogradouro ?? string.Empty).Trim(),
            Numero = (viewModel.NovoEnderecoNumero ?? string.Empty).Trim(),
            Bairro = (viewModel.NovoEnderecoBairro ?? string.Empty).Trim(),
            Cidade = (viewModel.NovoEnderecoCidade ?? string.Empty).Trim(),
            Estado = (viewModel.NovoEnderecoEstado ?? string.Empty).Trim().ToUpperInvariant(),
            Cep = (viewModel.NovoEnderecoCep ?? string.Empty).Trim(),
            Complemento = string.IsNullOrWhiteSpace(viewModel.NovoEnderecoComplemento)
                ? null
                : viewModel.NovoEnderecoComplemento.Trim(),
            Principal = principal
        };
    }

    private static List<(string Campo, string Mensagem)> ObterErrosNovoEndereco(CriarPedidoViewModel viewModel)
    {
        var erros = new List<(string Campo, string Mensagem)>();

        if (string.IsNullOrWhiteSpace(viewModel.NovoEnderecoLogradouro))
        {
            erros.Add((nameof(viewModel.NovoEnderecoLogradouro), "Informe o logradouro."));
        }

        if (string.IsNullOrWhiteSpace(viewModel.NovoEnderecoNumero))
        {
            erros.Add((nameof(viewModel.NovoEnderecoNumero), "Informe o numero."));
        }

        if (string.IsNullOrWhiteSpace(viewModel.NovoEnderecoBairro))
        {
            erros.Add((nameof(viewModel.NovoEnderecoBairro), "Informe o bairro."));
        }

        if (string.IsNullOrWhiteSpace(viewModel.NovoEnderecoCidade))
        {
            erros.Add((nameof(viewModel.NovoEnderecoCidade), "Informe a cidade."));
        }

        if (string.IsNullOrWhiteSpace(viewModel.NovoEnderecoEstado) || viewModel.NovoEnderecoEstado.Trim().Length != 2)
        {
            erros.Add((nameof(viewModel.NovoEnderecoEstado), "Informe o estado com 2 letras (UF)."));
        }

        var cep = (viewModel.NovoEnderecoCep ?? string.Empty).Trim();
        if (cep.Length != 8 || !cep.All(char.IsDigit))
        {
            erros.Add((nameof(viewModel.NovoEnderecoCep), "Informe o CEP com 8 numeros (somente digitos)."));
        }

        return erros;
    }

    private static Atendimento CriarAtendimento(CriarPedidoViewModel viewModel)
    {
        return viewModel.TipoAtendimento switch
        {
            TipoAtendimento.Presencial => new AtendimentoPresencial
            {
                Observacoes = viewModel.Observacoes
            },
            TipoAtendimento.DeliveryProprio => new AtendimentoDeliveryProprio
            {
                Observacoes = viewModel.Observacoes,
                EnderecoEntregaId = viewModel.EnderecoId!.Value,
                TaxaFixa = TaxaFixaDeliveryProprioPadrao
            },
            TipoAtendimento.DeliveryAplicativo => new AtendimentoDeliveryAplicativo
            {
                Observacoes = viewModel.Observacoes,
                NomeAplicativo = string.IsNullOrWhiteSpace(viewModel.NomeAplicativo)
                    ? AplicativosParceiros[0]
                    : viewModel.NomeAplicativo.Trim(),
                EnderecoEntregaAppId = viewModel.EnderecoId,
                TaxaPercentualDiurna = 0.04m,
                TaxaPercentualNoturna = 0.06m
            },
            _ => throw new InvalidOperationException("Tipo de atendimento invalido.")
        };
    }
}
