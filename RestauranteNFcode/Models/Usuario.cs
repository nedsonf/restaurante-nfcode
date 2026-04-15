using System.ComponentModel.DataAnnotations;

namespace RestauranteNFcode.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [StringLength(160)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string SenhaHash { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    public string? Telefone { get; set; }

    public bool IsAdmin { get; set; }

    public List<Endereco> Enderecos { get; set; } = [];
    public List<Pedido> Pedidos { get; set; } = [];
    public List<Reserva> Reservas { get; set; } = [];
}
