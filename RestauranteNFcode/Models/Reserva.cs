using System.ComponentModel.DataAnnotations;

namespace RestauranteNFcode.Models;

public class Reserva
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public DateTime DataHoraReserva { get; set; }

    [Range(1, 40)]
    public int? NumeroMesa { get; set; }

    [Range(1, 12)]
    public int QuantidadePessoas { get; set; }

    [StringLength(200)]
    public string? Observacoes { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.Now;
}
