using Microsoft.AspNetCore.Mvc;
using RestauranteNFcode.Controllers;
using RestauranteNFcode.Models;
using RestauranteNFcode.Services;
using RestauranteNFcode.Tests.Helpers;
using RestauranteNFcode.ViewModels;

namespace RestauranteNFcode.Tests.Controllers;

public class ReservaControllerCrudTests
{
    [Fact]
    public async Task NovaPost_DeveCriarReservaQuandoDadosValidos()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Cliente", Email = "cli@x.com", SenhaHash = "hash" });
        context.ConfiguracoesReserva.Add(new ConfiguracaoReserva
        {
            Id = 99,
            HoraInicioAlmoco = new TimeOnly(11, 0),
            HoraFimAlmoco = new TimeOnly(14, 0),
            IntervaloAlmocoMinutos = 30,
            HoraInicioJantar = new TimeOnly(18, 0),
            HoraFimJantar = new TimeOnly(22, 0),
            IntervaloJantarMinutos = 30
        });
        await context.SaveChangesAsync();

        var controller = new ReservaController(context, new ReservaService());
        ControllerTestHelper.SetupControllerSession(controller, 1);

        var vm = new ReservaViewModel
        {
            DataReserva = DateTime.Today.AddDays(1),
            PeriodoSelecionado = "noite",
            HoraSelecionada = "18:00",
            NumeroMesa = 4,
            QuantidadePessoas = 2
        };

        var result = await controller.Nova(vm, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Minhas", redirect.ActionName);
        Assert.Single(context.Reservas.Where(r => r.UsuarioId == 1 && r.NumeroMesa == 4));
    }

    [Fact]
    public async Task NovaPost_DeveBloquearQuandoMesaJaReservadaNoMesmoHorario()
    {
        await using var context = TestDbContextFactory.Create();
        var dataReserva = DateTime.Today.AddDays(1).Date.AddHours(18);

        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Cliente", Email = "cli@x.com", SenhaHash = "hash" });
        context.ConfiguracoesReserva.Add(new ConfiguracaoReserva
        {
            Id = 100,
            HoraInicioAlmoco = new TimeOnly(11, 0),
            HoraFimAlmoco = new TimeOnly(14, 0),
            IntervaloAlmocoMinutos = 30,
            HoraInicioJantar = new TimeOnly(18, 0),
            HoraFimJantar = new TimeOnly(22, 0),
            IntervaloJantarMinutos = 30
        });
        context.Reservas.Add(new Reserva
        {
            UsuarioId = 1,
            DataHoraReserva = dataReserva,
            NumeroMesa = 5,
            QuantidadePessoas = 2
        });

        await context.SaveChangesAsync();

        var controller = new ReservaController(context, new ReservaService());
        ControllerTestHelper.SetupControllerSession(controller, 1);

        var vm = new ReservaViewModel
        {
            DataReserva = DateTime.Today.AddDays(1),
            PeriodoSelecionado = "noite",
            HoraSelecionada = "18:00",
            NumeroMesa = 5,
            QuantidadePessoas = 3
        };

        var result = await controller.Nova(vm, CancellationToken.None);

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Contains(nameof(ReservaViewModel.NumeroMesa), controller.ModelState.Keys);
        Assert.Single(context.Reservas.Where(r => r.NumeroMesa == 5 && r.DataHoraReserva == dataReserva));
    }
}
