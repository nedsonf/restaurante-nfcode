namespace RestauranteNFcode.Services;

public class ReservaService : IReservaService
{
    public IReadOnlyCollection<TimeOnly> GerarHorariosDisponiveis(
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int intervaloMinutos)
    {
        if (intervaloMinutos <= 0 || horaFim < horaInicio)
        {
            return [];
        }

        var horarios = new List<TimeOnly>();
        var horarioAtual = horaInicio;
        var limiteMaximo = 300;
        var contador = 0;

        while (horarioAtual <= horaFim && contador < limiteMaximo)
        {
            horarios.Add(horarioAtual);
            horarioAtual = horarioAtual.AddMinutes(intervaloMinutos);
            contador++;
        }

        return horarios;
    }

    public IReadOnlyCollection<string> ValidarReserva(
        DateTime dataHoraReserva,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int intervaloMinutos,
        DateTime? referenciaAtual = null)
    {
        var agora = referenciaAtual ?? DateTime.Now;
        var erros = new List<string>();

        if (dataHoraReserva.Date < agora.Date.AddDays(1))
        {
            erros.Add("A reserva precisa ser feita com no minimo 1 dia de antecedencia.");
        }

        var horarioReserva = TimeOnly.FromDateTime(dataHoraReserva);
        if (horarioReserva < horaInicio || horarioReserva > horaFim)
        {
            erros.Add($"Reservas sao permitidas entre {horaInicio:HH\\:mm} e {horaFim:HH\\:mm}.");
            return erros;
        }

        var horariosPermitidos = GerarHorariosDisponiveis(horaInicio, horaFim, intervaloMinutos);
        if (!horariosPermitidos.Contains(horarioReserva))
        {
            erros.Add("Escolha um horario valido da grade de reservas.");
        }

        return erros;
    }
}
