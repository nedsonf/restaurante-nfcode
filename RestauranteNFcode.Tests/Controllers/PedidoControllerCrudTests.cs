using Microsoft.AspNetCore.Mvc;
using RestauranteNFcode.Controllers;
using RestauranteNFcode.Models;
using RestauranteNFcode.Services;
using RestauranteNFcode.Tests.Helpers;
using RestauranteNFcode.ViewModels;

namespace RestauranteNFcode.Tests.Controllers;

public class PedidoControllerCrudTests
{
    [Fact]
    public async Task NovoPost_DeveCriarPedidoPresencialComSnapshot()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Cliente", Email = "cli@x.com", SenhaHash = "hash" });
        context.ItensCardapio.Add(new ItemCardapio { Id = 1001, Nome = "Prato", Preco = 30m, Periodo = Periodo.Almoço, Ativo = true });
        await context.SaveChangesAsync();

        var pedidoService = new PedidoService();
        var usuarioService = new UsuarioService(context);
        var controller = new PedidoController(context, pedidoService, usuarioService);
        ControllerTestHelper.SetupControllerSession(controller, 1);

        var vm = new CriarPedidoViewModel
        {
            PeriodoPedido = Periodo.Almoço,
            TipoAtendimento = TipoAtendimento.Presencial,
            ItemIdsSelecionados = new List<int> { 1001 }
        };

        var result = await controller.Novo(vm, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Confirmacao", redirect.ActionName);
        var pedido = Assert.Single(context.Pedidos);
        Assert.Equal(30m, pedido.ValorSubtotal);
        Assert.Equal(30m, pedido.ValorTotal);
        Assert.Single(pedido.ItensSnapshot);
        Assert.IsType<AtendimentoPresencial>(pedido.Atendimento);
    }

    [Fact]
    public async Task NovoPost_DeveFalharQuandoAplicativoInvalido()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Cliente", Email = "cli@x.com", SenhaHash = "hash" });
        context.ItensCardapio.Add(new ItemCardapio { Id = 1002, Nome = "Prato", Preco = 45m, Periodo = Periodo.Jantar, Ativo = true });
        context.Enderecos.Add(new Endereco
        {
            Id = 10,
            UsuarioId = 1,
            Logradouro = "Rua A",
            Numero = "10",
            Bairro = "Centro",
            Cidade = "SP",
            Estado = "SP",
            Cep = "01001000",
            Principal = true
        });
        await context.SaveChangesAsync();

        var controller = new PedidoController(context, new PedidoService(), new UsuarioService(context));
        ControllerTestHelper.SetupControllerSession(controller, 1);

        var vm = new CriarPedidoViewModel
        {
            PeriodoPedido = Periodo.Jantar,
            TipoAtendimento = TipoAtendimento.DeliveryAplicativo,
            ItemIdsSelecionados = new List<int> { 1002 },
            EnderecoId = 10,
            NomeAplicativo = "ParceiroFake"
        };

        var result = await controller.Novo(vm, CancellationToken.None);

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Contains(nameof(CriarPedidoViewModel.NomeAplicativo), controller.ModelState.Keys);
        Assert.Empty(context.Pedidos);
    }

    [Fact]
    public async Task AdicionarEndereco_DeveSalvarEnderecoENotificarSucesso()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Cliente", Email = "cli@x.com", SenhaHash = "hash" });
        await context.SaveChangesAsync();

        var controller = new PedidoController(context, new PedidoService(), new UsuarioService(context));
        ControllerTestHelper.SetupControllerSession(controller, 1);

        var vm = new CriarPedidoViewModel
        {
            NovoEnderecoLogradouro = "Rua Nova",
            NovoEnderecoNumero = "99",
            NovoEnderecoBairro = "Centro",
            NovoEnderecoCidade = "Sao Paulo",
            NovoEnderecoEstado = "SP",
            NovoEnderecoCep = "01002000"
        };

        var result = await controller.AdicionarEndereco(vm, CancellationToken.None);

        var json = Assert.IsType<JsonResult>(result);
        Assert.NotNull(json.Value);
        Assert.Single(context.Enderecos.Where(e => e.UsuarioId == 1));
    }
}
