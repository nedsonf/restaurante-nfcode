using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Data;
using RestauranteNFcode.Models;
using RestauranteNFcode.Services;
using RestauranteNFcode.ViewModels;

namespace RestauranteNFcode.Controllers;

[Route("reservas")]
public class ReservaController(RestauranteDbContext context, IReservaService reservaService) : Controller
{
    private const string PeriodoDia = "dia";
    private const string PeriodoNoite = "noite";

    [HttpGet("nova")]
    public async Task<IActionResult> Nova(CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return RedirectToAction("Login", "Conta");
        }

        var configuracao = await ObterConfiguracaoReservaAsync(cancellationToken);
        var viewModel = new ReservaViewModel
        {
            DataReserva = DateTime.Today.AddDays(1),
            PeriodoSelecionado = PeriodoDia,
            HoraSelecionada = configuracao.HoraInicioAlmoco.ToString("HH:mm", CultureInfo.InvariantCulture),
            DataHoraReserva = DateTime.Today.AddDays(1).Date.Add(configuracao.HoraInicioAlmoco.ToTimeSpan())
        };

        await PrepararTelaNovaReservaAsync(viewModel, configuracao, cancellationToken);
        return View(viewModel);
    }

    [HttpPost("nova")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nova(ReservaViewModel viewModel, CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return RedirectToAction("Login", "Conta");
        }

        var configuracao = await ObterConfiguracaoReservaAsync(cancellationToken);
        viewModel.DataReserva = viewModel.DataReserva.Date;
        viewModel.PeriodoSelecionado = NormalizarPeriodo(viewModel.PeriodoSelecionado);

        var janela = ObterJanelaPorPeriodo(configuracao, viewModel.PeriodoSelecionado);
        if (!TimeOnly.TryParseExact(
                viewModel.HoraSelecionada,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var horaSelecionada))
        {
            ModelState.AddModelError(nameof(viewModel.HoraSelecionada), "Selecione um horario valido.");
            horaSelecionada = janela.HoraInicio;
        }

        viewModel.DataHoraReserva = viewModel.DataReserva.Add(horaSelecionada.ToTimeSpan());

        if (!ModelState.IsValid)
        {
            await PrepararTelaNovaReservaAsync(viewModel, configuracao, cancellationToken);
            return View(viewModel);
        }

        var erros = reservaService.ValidarReserva(
            viewModel.DataHoraReserva,
            janela.HoraInicio,
            janela.HoraFim,
            janela.IntervaloMinutos);
        foreach (var erro in erros)
        {
            ModelState.AddModelError(nameof(viewModel.DataHoraReserva), erro);
        }

        if (viewModel.NumeroMesa is not null)
        {
            var mesaOcupada = await context.Reservas
                .AsNoTracking()
                .AnyAsync(
                    reserva => reserva.NumeroMesa == viewModel.NumeroMesa &&
                               reserva.DataHoraReserva == viewModel.DataHoraReserva,
                    cancellationToken);

            if (mesaOcupada)
            {
                ModelState.AddModelError(nameof(viewModel.NumeroMesa), "Esta mesa ja esta reservada para esse horario.");
            }
        }

        if (!ModelState.IsValid)
        {
            await PrepararTelaNovaReservaAsync(viewModel, configuracao, cancellationToken);
            return View(viewModel);
        }

        var reserva = new Reserva
        {
            UsuarioId = usuarioId.Value,
            DataHoraReserva = viewModel.DataHoraReserva,
            NumeroMesa = viewModel.NumeroMesa,
            QuantidadePessoas = viewModel.QuantidadePessoas,
            Observacoes = viewModel.Observacoes
        };

        context.Reservas.Add(reserva);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(viewModel.NumeroMesa), "Outro cliente acabou de reservar essa mesa nesse horario. Escolha outra mesa.");
            await PrepararTelaNovaReservaAsync(viewModel, configuracao, cancellationToken);
            return View(viewModel);
        }

        TempData["MensagemSucesso"] = "Reserva registrada com sucesso.";
        return RedirectToAction(nameof(Minhas));
    }

    [HttpGet("disponibilidade")]
    public async Task<IActionResult> Disponibilidade(DateTime data, string hora, CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return Unauthorized();
        }

        if (!TimeOnly.TryParseExact(hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var horaSelecionada))
        {
            return BadRequest(new { erro = "Horario invalido." });
        }

        var dataHora = data.Date.Add(horaSelecionada.ToTimeSpan());
        var mesasOcupadas = await ObterMesasOcupadasAsync(dataHora, cancellationToken);
        return Json(new { mesasOcupadas });
    }

    [HttpGet("minhas")]
    public async Task<IActionResult> Minhas(CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId is null)
        {
            return RedirectToAction("Login", "Conta");
        }

        var reservas = await context.Reservas
            .AsNoTracking()
            .Where(reserva => reserva.UsuarioId == usuarioId.Value)
            .OrderBy(reserva => reserva.DataHoraReserva)
            .ToListAsync(cancellationToken);

        return View(reservas);
    }

    private async Task PrepararTelaNovaReservaAsync(
        ReservaViewModel viewModel,
        ConfiguracaoReserva configuracao,
        CancellationToken cancellationToken)
    {
        viewModel.PeriodoSelecionado = NormalizarPeriodo(viewModel.PeriodoSelecionado);

        var horariosDia = reservaService.GerarHorariosDisponiveis(
                configuracao.HoraInicioAlmoco,
                configuracao.HoraFimAlmoco,
                configuracao.IntervaloAlmocoMinutos)
            .Select(horario => horario.ToString("HH:mm", CultureInfo.InvariantCulture))
            .ToList();

        var horariosNoite = reservaService.GerarHorariosDisponiveis(
                configuracao.HoraInicioJantar,
                configuracao.HoraFimJantar,
                configuracao.IntervaloJantarMinutos)
            .Select(horario => horario.ToString("HH:mm", CultureInfo.InvariantCulture))
            .ToList();

        if (!horariosDia.Any())
        {
            horariosDia.Add(configuracao.HoraInicioAlmoco.ToString("HH:mm", CultureInfo.InvariantCulture));
        }

        if (!horariosNoite.Any())
        {
            horariosNoite.Add(configuracao.HoraInicioJantar.ToString("HH:mm", CultureInfo.InvariantCulture));
        }

        var horariosAtivos = viewModel.PeriodoSelecionado == PeriodoDia ? horariosDia : horariosNoite;

        if (!horariosAtivos.Contains(viewModel.HoraSelecionada))
        {
            viewModel.HoraSelecionada = horariosAtivos[0];
        }

        if (viewModel.DataReserva.Year < 2000)
        {
            viewModel.DataReserva = DateTime.Today.AddDays(1);
        }

        if (TimeOnly.TryParseExact(
                viewModel.HoraSelecionada,
                "HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var horaSelecionada))
        {
            viewModel.DataHoraReserva = viewModel.DataReserva.Date.Add(horaSelecionada.ToTimeSpan());
            viewModel.MesasOcupadas = await ObterMesasOcupadasAsync(viewModel.DataHoraReserva, cancellationToken);
        }
        else
        {
            viewModel.MesasOcupadas = [];
        }

        viewModel.HorariosDia = horariosDia;
        viewModel.HorariosNoite = horariosNoite;
        viewModel.HorariosDisponiveis = horariosAtivos;
        viewModel.HoraInicioDia = configuracao.HoraInicioAlmoco.ToString("HH:mm", CultureInfo.InvariantCulture);
        viewModel.HoraFimDia = configuracao.HoraFimAlmoco.ToString("HH:mm", CultureInfo.InvariantCulture);
        viewModel.HoraInicioNoite = configuracao.HoraInicioJantar.ToString("HH:mm", CultureInfo.InvariantCulture);
        viewModel.HoraFimNoite = configuracao.HoraFimJantar.ToString("HH:mm", CultureInfo.InvariantCulture);
        viewModel.MapaMesas = ReservaMapaPadrao.Mesas;
    }

    private static (TimeOnly HoraInicio, TimeOnly HoraFim, int IntervaloMinutos) ObterJanelaPorPeriodo(
        ConfiguracaoReserva configuracao,
        string periodoSelecionado)
    {
        if (periodoSelecionado == PeriodoDia)
        {
            return (configuracao.HoraInicioAlmoco, configuracao.HoraFimAlmoco, configuracao.IntervaloAlmocoMinutos);
        }

        return (configuracao.HoraInicioJantar, configuracao.HoraFimJantar, configuracao.IntervaloJantarMinutos);
    }

    private static string NormalizarPeriodo(string? periodoSelecionado)
    {
        return string.Equals(periodoSelecionado, PeriodoDia, StringComparison.OrdinalIgnoreCase)
            ? PeriodoDia
            : PeriodoNoite;
    }

    private async Task<ConfiguracaoReserva> ObterConfiguracaoReservaAsync(CancellationToken cancellationToken)
    {
        return await context.ConfiguracoesReserva
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? new ConfiguracaoReserva();
    }

    private async Task<IReadOnlyCollection<int>> ObterMesasOcupadasAsync(DateTime dataHora, CancellationToken cancellationToken)
    {
        return await context.Reservas
            .AsNoTracking()
            .Where(reserva => reserva.DataHoraReserva == dataHora && reserva.NumeroMesa.HasValue)
            .Select(reserva => reserva.NumeroMesa!.Value)
            .ToListAsync(cancellationToken);
    }
}
