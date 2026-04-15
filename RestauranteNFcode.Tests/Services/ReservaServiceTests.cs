using RestauranteNFcode.Services;

namespace RestauranteNFcode.Tests.Services;

public class ReservaServiceTests
{
    private readonly ReservaService _service = new();

    [Fact]
    public void GerarHorariosDisponiveis_DeveGerarGradeComIntervaloCorreto()
    {
        var horarios = _service.GerarHorariosDisponiveis(new TimeOnly(18, 0), new TimeOnly(19, 0), 30);

        Assert.Equal(3, horarios.Count);
        Assert.Contains(new TimeOnly(18, 0), horarios);
        Assert.Contains(new TimeOnly(18, 30), horarios);
        Assert.Contains(new TimeOnly(19, 0), horarios);
    }

    [Fact]
    public void ValidarReserva_DeveFalharQuandoSemAntecedenciaMinima()
    {
        var referencia = new DateTime(2026, 4, 15, 10, 0, 0);
        var dataReserva = new DateTime(2026, 4, 15, 19, 0, 0);

        var erros = _service.ValidarReserva(dataReserva, new TimeOnly(18, 0), new TimeOnly(22, 0), 30, referencia);

        Assert.Contains(erros, erro => erro.Contains("1 dia de antecedencia"));
    }

    [Fact]
    public void ValidarReserva_DeveFalharQuandoForaDaJanela()
    {
        var referencia = new DateTime(2026, 4, 15, 10, 0, 0);
        var dataReserva = new DateTime(2026, 4, 16, 23, 0, 0);

        var erros = _service.ValidarReserva(dataReserva, new TimeOnly(18, 0), new TimeOnly(22, 0), 30, referencia);

        Assert.Contains(erros, erro => erro.Contains("Reservas sao permitidas"));
    }

    [Fact]
    public void ValidarReserva_DeveFalharQuandoHorarioNaoSegueIntervalo()
    {
        var referencia = new DateTime(2026, 4, 15, 10, 0, 0);
        var dataReserva = new DateTime(2026, 4, 16, 18, 10, 0);

        var erros = _service.ValidarReserva(dataReserva, new TimeOnly(18, 0), new TimeOnly(22, 0), 30, referencia);

        Assert.Contains(erros, erro => erro.Contains("grade de reservas"));
    }
}
