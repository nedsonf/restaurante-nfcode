using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RestauranteNFcode.Models;

public class ItemCardapio
{
    public int Id { get; set; }

    [Required]
    [StringLength(140)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Descricao { get; set; }

    [Precision(10, 2)]
    public decimal Preco { get; set; }

    public Periodo Periodo { get; set; }

    public bool Ativo { get; set; } = true;

    public bool SugestaoDoChefe { get; set; }

    public ICollection<Ingrediente> Ingredientes { get; set; } = [];
    public ICollection<Pedido> Pedidos { get; set; } = [];
}
