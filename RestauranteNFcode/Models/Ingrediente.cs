using System.ComponentModel.DataAnnotations;

namespace RestauranteNFcode.Models;

public class Ingrediente
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Nome { get; set; } = string.Empty;

    public bool Alergeno { get; set; }

    public ICollection<ItemCardapio> ItensCardapio { get; set; } = [];
}
