using System.ComponentModel.DataAnnotations;

namespace RestauranteNFcode.Models;

public class ConfiguracaoReserva
{
    public int Id { get; set; }

    public TimeOnly HoraInicioAlmoco { get; set; } = new(11, 0);

    public TimeOnly HoraFimAlmoco { get; set; } = new(14, 0);

    [Range(5, 120)]
    public int IntervaloAlmocoMinutos { get; set; } = 30;

    public TimeOnly HoraInicioJantar { get; set; } = new(18, 0);

    public TimeOnly HoraFimJantar { get; set; } = new(22, 0);

    [Range(5, 120)]
    public int IntervaloJantarMinutos { get; set; } = 30;
}
