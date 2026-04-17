using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Data;
using RestauranteNFcode.Models;
using RestauranteNFcode.ViewModels;
using System.Globalization;

namespace RestauranteNFcode.Controllers;

[Route("admin")]
public class AdminController(RestauranteDbContext context) : Controller
{
    private const int PeriodoAmbos = 3;
    private const int LimiteAtivosPorPeriodo = 20;

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(
        DateTime? dataInicio,
        DateTime? dataFim,
        DateTime? dataSugestao,
        int? periodoReservaConfig,
        CancellationToken cancellationToken)
    {
        if (!await UsuarioEhAdminAsync(cancellationToken))
        {
            return RedirectToAction("Index", "Home");
        }

        var inicio = dataInicio?.Date ?? DateTime.Today.AddDays(-30);
        var fim = dataFim?.Date.AddDays(1).AddTicks(-1) ?? DateTime.Today.AddDays(1).AddTicks(-1);
        var dataBaseSugestao = dataSugestao is null || dataSugestao.Value.Year < 2000
            ? DateTime.Today
            : dataSugestao.Value;
        var dataRef = DateOnly.FromDateTime(dataBaseSugestao.Date);
        var dataInicioRef = DateOnly.FromDateTime(inicio.Date);
        var dataFimRef = DateOnly.FromDateTime(fim.Date);

        var sugestoesDoDia = await context.SugestoesDoDia
            .AsNoTracking()
            .Where(sugestao => sugestao.DataReferencia == dataRef)
            .ToListAsync(cancellationToken);

        var sugestoesPeriodoIntervalo = await context.SugestoesDoDia
            .AsNoTracking()
            .Where(sugestao => sugestao.DataReferencia >= dataInicioRef && sugestao.DataReferencia <= dataFimRef)
            .Select(sugestao => new { sugestao.DataReferencia, sugestao.Periodo, sugestao.ItemCardapioId })
            .ToListAsync(cancellationToken);

        var sugestaoPorDataPeriodo = sugestoesPeriodoIntervalo
            .GroupBy(s => (s.DataReferencia, s.Periodo))
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Last().ItemCardapioId);

        var pedidosQuery = context.Pedidos
            .AsNoTracking()
            .Include(p => p.Atendimento)
            .Include(p => p.ItensCardapio)
            .Include(p => p.ItensSnapshot)
            .Where(p => p.CriadoEm >= inicio && p.CriadoEm <= fim);

        var faturamentoPorTipo = await pedidosQuery
            .GroupBy(p => p.Atendimento is AtendimentoPresencial
                ? "Presencial"
                : p.Atendimento is AtendimentoDeliveryProprio
                    ? "Delivery Proprio"
                    : p.Atendimento is AtendimentoDeliveryAplicativo
                        ? "Delivery App"
                        : "Outro")
            .Select(g => new FaturamentoPorTipoViewModel(
                g.Key,
                g.Sum(p => p.ValorTotal)))
            .ToListAsync(cancellationToken);

        var pedidosLista = await pedidosQuery.ToListAsync(cancellationToken);

        var itensMaisVendidos = pedidosLista
            .SelectMany(pedido =>
            {
                if (pedido.ItensSnapshot.Any())
                {
                    return pedido.ItensSnapshot.Select(itemSnapshot => new
                    {
                        Id = itemSnapshot.ItemCardapioId,
                        Nome = itemSnapshot.NomeItem,
                        TeveDesconto = itemSnapshot.TeveDescontoChef,
                        ValorCobrado = itemSnapshot.PrecoCobrado
                    });
                }

                return pedido.ItensCardapio.Select(item =>
                {
                    var chaveSugestao = (DateOnly.FromDateTime(pedido.CriadoEm.Date), pedido.PeriodoPedido);
                    var teveDesconto = sugestaoPorDataPeriodo.TryGetValue(chaveSugestao, out var itemSugestaoId)
                        && itemSugestaoId == item.Id;
                    var valorCobrado = teveDesconto ? Math.Round(item.Preco * 0.8m, 2) : item.Preco;
                    return new { Id = item.Id, Nome = item.Nome, TeveDesconto = teveDesconto, ValorCobrado = valorCobrado };
                });
            })
            .GroupBy(x => new { x.Id, x.Nome })
            .Select(g => new ItemMaisVendidoViewModel(
                g.Key.Nome,
                g.Any(x => x.TeveDesconto),
                g.Count(),
                g.Sum(x => x.ValorCobrado)))
            .OrderByDescending(x => x.Quantidade)
            .ThenBy(x => x.Nome)
            .Take(20)
            .ToList();

        var itensAlmoco = await context.ItensCardapio
            .AsNoTracking()
            .Where(item => (int)item.Periodo == 1)
            .OrderByDescending(item => item.Ativo)
            .ThenBy(item => item.Nome)
            .ToListAsync(cancellationToken);

        var itensJantar = await context.ItensCardapio
            .AsNoTracking()
            .Where(item => (int)item.Periodo == 2)
            .OrderByDescending(item => item.Ativo)
            .ThenBy(item => item.Nome)
            .ToListAsync(cancellationToken);

        var quantidadeAtivosAlmoco = itensAlmoco.Count(item => item.Ativo);
        var quantidadeAtivosJantar = itensJantar.Count(item => item.Ativo);

        var sugestaoAlmocoId = sugestoesDoDia
            .FirstOrDefault(sugestao => sugestao.Periodo == (Periodo)1)
            ?.ItemCardapioId;
        var sugestaoJantarId = sugestoesDoDia
            .FirstOrDefault(sugestao => sugestao.Periodo == (Periodo)2)
            ?.ItemCardapioId;

        foreach (var item in itensAlmoco)
        {
            item.SugestaoDoChefe = item.Id == sugestaoAlmocoId;
        }

        foreach (var item in itensJantar)
        {
            item.SugestaoDoChefe = item.Id == sugestaoJantarId;
        }

        var pedidosRecentes = await context.Pedidos
            .AsNoTracking()
            .Include(p => p.ItensCardapio)
            .Include(p => p.ItensSnapshot)
            .Include(p => p.Atendimento)
            .Include(p => p.Usuario)
            .OrderByDescending(p => p.CriadoEm)
            .Take(15)
            .ToListAsync(cancellationToken);

        var reservasRecentes = await context.Reservas
            .AsNoTracking()
            .Include(r => r.Usuario)
            .OrderByDescending(r => r.DataHoraReserva)
            .Take(15)
            .ToListAsync(cancellationToken);

        var configuracaoReserva = await ObterConfiguracaoReservaAsync(cancellationToken);
        var periodoSelecionado = periodoReservaConfig is 2 ? 2 : 1;

        var viewModel = new AdminDashboardViewModel
        {
            DataInicio = inicio.Date,
            DataFim = fim.Date,
            DataSugestao = dataRef.ToDateTime(TimeOnly.MinValue),
            PeriodoConfiguracaoSelecionado = periodoSelecionado,
            HoraInicioReservaAlmoco = configuracaoReserva.HoraInicioAlmoco,
            HoraFimReservaAlmoco = configuracaoReserva.HoraFimAlmoco,
            IntervaloReservaAlmocoMinutos = configuracaoReserva.IntervaloAlmocoMinutos,
            HoraInicioReservaJantar = configuracaoReserva.HoraInicioJantar,
            HoraFimReservaJantar = configuracaoReserva.HoraFimJantar,
            IntervaloReservaJantarMinutos = configuracaoReserva.IntervaloJantarMinutos,
            SugestaoAlmocoId = sugestaoAlmocoId,
            SugestaoJantarId = sugestaoJantarId,
            QuantidadeAtivosAlmoco = quantidadeAtivosAlmoco,
            QuantidadeAtivosJantar = quantidadeAtivosJantar,
            OpcoesAlmoco = itensAlmoco.Where(item => item.Ativo).Select(item => new OpcaoSugestaoViewModel(item.Id, item.Nome)).ToList(),
            OpcoesJantar = itensJantar.Where(item => item.Ativo).Select(item => new OpcaoSugestaoViewModel(item.Id, item.Nome)).ToList(),
            FaturamentoPorTipo = faturamentoPorTipo,
            ItensMaisVendidos = itensMaisVendidos,
            ItensAlmoco = itensAlmoco,
            ItensJantar = itensJantar,
            PedidosRecentes = pedidosRecentes,
            ReservasRecentes = reservasRecentes
        };

        return View(viewModel);
    }

    [HttpPost("dashboard/sugestoes")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AtualizarSugestoes(
        DateTime dataSugestao,
        int? sugestaoAlmocoId,
        int? sugestaoJantarId,
        CancellationToken cancellationToken)
    {
        if (!await UsuarioEhAdminAsync(cancellationToken))
        {
            return RedirectToAction("Index", "Home");
        }

        if (sugestaoAlmocoId is null && sugestaoJantarId is null)
        {
            TempData["MensagemErro"] = "Selecione um prato para definir como sugestao do chef.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        var dataRef = DateOnly.FromDateTime(dataSugestao.Date);

        if (sugestaoAlmocoId is int almocoId)
        {
            var itemAlmocoValido = await context.ItensCardapio
                .AsNoTracking()
                .AnyAsync(item => item.Id == almocoId && (int)item.Periodo == 1 && item.Ativo, cancellationToken);

            if (!itemAlmocoValido)
            {
                TempData["MensagemErro"] = "O item de almoco selecionado nao e valido.";
                return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
            }

            await UpsertSugestaoAsync(dataRef, (Periodo)1, almocoId, cancellationToken);
        }

        if (sugestaoJantarId is int jantarId)
        {
            var itemJantarValido = await context.ItensCardapio
                .AsNoTracking()
                .AnyAsync(item => item.Id == jantarId && (int)item.Periodo == 2 && item.Ativo, cancellationToken);

            if (!itemJantarValido)
            {
                TempData["MensagemErro"] = "O item de jantar selecionado nao e valido.";
                return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
            }

            await UpsertSugestaoAsync(dataRef, (Periodo)2, jantarId, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        TempData["MensagemSucesso"] = "Sugestao do chef atualizada.";
        return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
    }

    [HttpPost("dashboard/reservas/configuracao")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AtualizarConfiguracaoReserva(
        DateTime dataSugestao,
        int periodoReservaConfig,
        string horaInicioReserva,
        string horaFimReserva,
        int intervaloReservaMinutos,
        CancellationToken cancellationToken)
    {
        if (!await UsuarioEhAdminAsync(cancellationToken))
        {
            return RedirectToAction("Index", "Home");
        }

        if (!TimeOnly.TryParseExact(horaInicioReserva, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var horaInicio))
        {
            TempData["MensagemErro"] = "Hora inicial invalida.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd"), periodoReservaConfig });
        }

        if (!TimeOnly.TryParseExact(horaFimReserva, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var horaFim))
        {
            TempData["MensagemErro"] = "Hora final invalida.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd"), periodoReservaConfig });
        }

        if (horaFim < horaInicio)
        {
            TempData["MensagemErro"] = "A hora final precisa ser maior que a hora inicial.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd"), periodoReservaConfig });
        }

        if (intervaloReservaMinutos is < 5 or > 120)
        {
            TempData["MensagemErro"] = "Intervalo invalido. Use um valor entre 5 e 120 minutos.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd"), periodoReservaConfig });
        }

        if (periodoReservaConfig is not (1 or 2))
        {
            TempData["MensagemErro"] = "Periodo invalido para configuracao da reserva.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        var configuracao = await context.ConfiguracoesReserva
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (configuracao is null)
        {
            configuracao = new ConfiguracaoReserva();
            context.ConfiguracoesReserva.Add(configuracao);
        }

        if (periodoReservaConfig == 1)
        {
            configuracao.HoraInicioAlmoco = horaInicio;
            configuracao.HoraFimAlmoco = horaFim;
            configuracao.IntervaloAlmocoMinutos = intervaloReservaMinutos;
        }
        else
        {
            configuracao.HoraInicioJantar = horaInicio;
            configuracao.HoraFimJantar = horaFim;
            configuracao.IntervaloJantarMinutos = intervaloReservaMinutos;
        }

        await context.SaveChangesAsync(cancellationToken);
        TempData["MensagemSucesso"] = periodoReservaConfig == 1
            ? "Configuracao de reservas do almoco atualizada."
            : "Configuracao de reservas do jantar atualizada.";
        return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd"), periodoReservaConfig });
    }

    [HttpPost("dashboard/sugestoes/remover")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverSugestao(DateTime dataSugestao, int periodo, CancellationToken cancellationToken)
    {
        if (!await UsuarioEhAdminAsync(cancellationToken))
        {
            return RedirectToAction("Index", "Home");
        }

        var dataRef = DateOnly.FromDateTime(dataSugestao.Date);
        var registro = await context.SugestoesDoDia
            .FirstOrDefaultAsync(s => s.DataReferencia == dataRef && (int)s.Periodo == periodo, cancellationToken);

        if (registro is not null)
        {
            context.SugestoesDoDia.Remove(registro);
            await context.SaveChangesAsync(cancellationToken);
            TempData["MensagemSucesso"] = "Sugestao removida.";
        }

        return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
    }

    [HttpPost("dashboard/pratos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarPrato(
        DateTime dataSugestao,
        string nomePrato,
        string? descricaoPrato,
        string precoPrato,
        int periodoPrato,
        CancellationToken cancellationToken)
    {
        if (!await UsuarioEhAdminAsync(cancellationToken))
        {
            return RedirectToAction("Index", "Home");
        }

        if (string.IsNullOrWhiteSpace(nomePrato))
        {
            TempData["MensagemErro"] = "Informe o nome do prato.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        if (!TryParsePreco(precoPrato, out var precoNormalizado) || precoNormalizado <= 0)
        {
            TempData["MensagemErro"] = "Informe um preco valido maior que zero. Exemplo: 10,90";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        if (periodoPrato is < 1 or > PeriodoAmbos)
        {
            TempData["MensagemErro"] = "Selecione o período do prato.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        if (periodoPrato == 1 || periodoPrato == 2)
        {
            var periodo = periodoPrato == 1 ? (Periodo)1 : (Periodo)2;
            if (!await PodeAtivarNoPeriodoAsync(periodo, null, cancellationToken))
            {
                var nomePeriodo = periodoPrato == 1 ? "almoco" : "jantar";
                TempData["MensagemErro"] = $"Limite de {LimiteAtivosPorPeriodo} pratos ativos no {nomePeriodo} atingido. Desative um prato para ativar outro.";
                return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
            }
        }
        else
        {
            var podeAtivarAlmoco = await PodeAtivarNoPeriodoAsync((Periodo)1, null, cancellationToken);
            var podeAtivarJantar = await PodeAtivarNoPeriodoAsync((Periodo)2, null, cancellationToken);
            if (!podeAtivarAlmoco || !podeAtivarJantar)
            {
                TempData["MensagemErro"] = $"Limite de {LimiteAtivosPorPeriodo} pratos ativos por periodo atingido. Desative um prato no almoco/jantar para cadastrar em ambos.";
                return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
            }
        }

        var nome = nomePrato.Trim();
        var descricao = string.IsNullOrWhiteSpace(descricaoPrato) ? null : descricaoPrato.Trim();

        context.ItensCardapio.Add(new ItemCardapio
        {
            Nome = nome,
            Descricao = descricao,
            Preco = Math.Round(precoNormalizado, 2),
            Periodo = periodoPrato == 2 ? (Periodo)2 : (Periodo)1,
            Ativo = true,
            SugestaoDoChefe = false
        });

        if (periodoPrato == PeriodoAmbos)
        {
            context.ItensCardapio.Add(new ItemCardapio
            {
                Nome = nome,
                Descricao = descricao,
                Preco = Math.Round(precoNormalizado, 2),
                Periodo = (Periodo)2,
                Ativo = true,
                SugestaoDoChefe = false
            });
        }

        await context.SaveChangesAsync(cancellationToken);

        TempData["MensagemSucesso"] = periodoPrato == PeriodoAmbos
            ? "Prato adicionado para almoço e jantar."
            : "Prato adicionado com sucesso.";

        return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
    }

    [HttpPost("dashboard/pratos/editar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarPrato(
        DateTime dataSugestao,
        int itemId,
        string nomePrato,
        string? descricaoPrato,
        string precoPrato,
        int periodoPrato,
        bool pratoDoChefe,
        bool pratoAtivo,
        CancellationToken cancellationToken)
    {
        if (!await UsuarioEhAdminAsync(cancellationToken))
        {
            return RedirectToAction("Index", "Home");
        }

        if (string.IsNullOrWhiteSpace(nomePrato))
        {
            TempData["MensagemErro"] = "Informe o nome do prato para editar.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        if (!TryParsePreco(precoPrato, out var precoNormalizado) || precoNormalizado <= 0)
        {
            TempData["MensagemErro"] = "Informe um preco valido maior que zero. Exemplo: 10,90";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        if (periodoPrato is not (1 or 2))
        {
            TempData["MensagemErro"] = "Periodo invalido para edicao.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        var item = await context.ItensCardapio
            .FirstOrDefaultAsync(i => i.Id == itemId, cancellationToken);

        if (item is null)
        {
            TempData["MensagemErro"] = "Prato nao encontrado.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        var periodoDestino = periodoPrato == 1 ? (Periodo)1 : (Periodo)2;
        if (pratoAtivo && !await PodeAtivarNoPeriodoAsync(periodoDestino, itemId, cancellationToken))
        {
            var nomePeriodo = periodoPrato == 1 ? "almoco" : "jantar";
            TempData["MensagemErro"] = $"Limite de {LimiteAtivosPorPeriodo} pratos ativos no {nomePeriodo} atingido. Desative um prato para ativar outro.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        var periodoAnterior = item.Periodo;
        var dataRef = DateOnly.FromDateTime(dataSugestao.Date);
        item.Nome = nomePrato.Trim();
        item.Descricao = string.IsNullOrWhiteSpace(descricaoPrato) ? null : descricaoPrato.Trim();
        item.Preco = Math.Round(precoNormalizado, 2);
        item.Periodo = periodoDestino;
        item.Ativo = pratoAtivo;
        item.SugestaoDoChefe = pratoDoChefe && pratoAtivo;

        if (!item.Ativo || periodoAnterior != periodoDestino)
        {
            var sugestoesItem = await context.SugestoesDoDia
                .Where(s => s.ItemCardapioId == item.Id)
                .ToListAsync(cancellationToken);
            if (sugestoesItem.Count > 0)
            {
                context.SugestoesDoDia.RemoveRange(sugestoesItem);
            }
        }
        else if (!pratoDoChefe)
        {
            var sugestaoAtual = await context.SugestoesDoDia
                .FirstOrDefaultAsync(
                    s => s.DataReferencia == dataRef
                         && s.Periodo == periodoDestino
                         && s.ItemCardapioId == item.Id,
                    cancellationToken);
            if (sugestaoAtual is not null)
            {
                context.SugestoesDoDia.Remove(sugestaoAtual);
            }
        }

        if (item.Ativo && pratoDoChefe)
        {
            await UpsertSugestaoAsync(dataRef, periodoDestino, item.Id, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
        TempData["MensagemSucesso"] = "Prato atualizado com sucesso.";
        return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
    }

    [HttpPost("dashboard/pratos/remover")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverPrato(DateTime dataSugestao, int itemId, CancellationToken cancellationToken)
    {
        if (!await UsuarioEhAdminAsync(cancellationToken))
        {
            return RedirectToAction("Index", "Home");
        }

        var item = await context.ItensCardapio
            .FirstOrDefaultAsync(i => i.Id == itemId, cancellationToken);

        if (item is null)
        {
            TempData["MensagemErro"] = "Prato nao encontrado.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        if (!item.Ativo)
        {
            TempData["MensagemErro"] = "Este prato ja esta desativado.";
            return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
        }

        item.Ativo = false;
        item.SugestaoDoChefe = false;

        var sugestoesItem = await context.SugestoesDoDia
            .Where(s => s.ItemCardapioId == item.Id)
            .ToListAsync(cancellationToken);
        if (sugestoesItem.Count > 0)
        {
            context.SugestoesDoDia.RemoveRange(sugestoesItem);
        }

        await context.SaveChangesAsync(cancellationToken);

        TempData["MensagemSucesso"] = "Prato desativado com sucesso.";
        return RedirectToAction(nameof(Dashboard), new { dataSugestao = dataSugestao.ToString("yyyy-MM-dd") });
    }

    private async Task<bool> PodeAtivarNoPeriodoAsync(Periodo periodo, int? itemIgnoradoId, CancellationToken cancellationToken)
    {
        var query = context.ItensCardapio
            .AsNoTracking()
            .Where(item => item.Periodo == periodo && item.Ativo);

        if (itemIgnoradoId.HasValue)
        {
            query = query.Where(item => item.Id != itemIgnoradoId.Value);
        }

        var quantidadeAtivos = await query.CountAsync(cancellationToken);
        return quantidadeAtivos < LimiteAtivosPorPeriodo;
    }

    private async Task UpsertSugestaoAsync(DateOnly dataRef, Periodo periodo, int itemId, CancellationToken cancellationToken)
    {
        var registro = await context.SugestoesDoDia
            .FirstOrDefaultAsync(s => s.DataReferencia == dataRef && s.Periodo == periodo, cancellationToken);

        if (registro is null)
        {
            context.SugestoesDoDia.Add(new SugestaoDoDia
            {
                DataReferencia = dataRef,
                Periodo = periodo,
                ItemCardapioId = itemId
            });
            return;
        }

        registro.ItemCardapioId = itemId;
    }

    private async Task<bool> UsuarioEhAdminAsync(CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (!usuarioId.HasValue)
        {
            return false;
        }

        if (HttpContext.Session.GetString("IsAdmin") == "1")
        {
            return true;
        }

        var ehAdminNoBanco = await context.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Id == usuarioId.Value)
            .Select(usuario => usuario.IsAdmin)
            .FirstOrDefaultAsync(cancellationToken);

        if (ehAdminNoBanco)
        {
            HttpContext.Session.SetString("IsAdmin", "1");
        }

        return ehAdminNoBanco;
    }

    private static bool TryParsePreco(string? valorTexto, out decimal preco)
    {
        preco = 0;
        if (string.IsNullOrWhiteSpace(valorTexto))
        {
            return false;
        }

        var valor = valorTexto.Trim();

        if (valor.Contains(',') && !valor.Contains('.'))
        {
            valor = valor.Replace(',', '.');
        }
        else if (valor.Contains(',') && valor.Contains('.'))
        {
            if (valor.LastIndexOf(',') > valor.LastIndexOf('.'))
            {
                valor = valor.Replace(".", string.Empty).Replace(',', '.');
            }
            else
            {
                valor = valor.Replace(",", string.Empty);
            }
        }

        return decimal.TryParse(
            valor,
            NumberStyles.Number | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out preco);
    }

    private async Task<ConfiguracaoReserva> ObterConfiguracaoReservaAsync(CancellationToken cancellationToken)
    {
        return await context.ConfiguracoesReserva
            .AsNoTracking()
            .OrderBy(configuracao => configuracao.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? new ConfiguracaoReserva();
    }
}
