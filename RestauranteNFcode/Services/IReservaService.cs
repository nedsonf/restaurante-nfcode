using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public interface IReservaService
{
    IReadOnlyCollection<string> ValidarReserva(
        DateTime dataHoraReserva,
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int intervaloMinutos,
        DateTime? referenciaAtual = null);

    IReadOnlyCollection<TimeOnly> GerarHorariosDisponiveis(
        TimeOnly horaInicio,
        TimeOnly horaFim,
        int intervaloMinutos);
}
