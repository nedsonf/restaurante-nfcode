using Microsoft.EntityFrameworkCore;

namespace RestauranteNFcode.Models;

[Index(nameof(DataReferencia), nameof(Periodo), IsUnique = true)]
public class SugestaoDoDia
{
    public int Id { get; set; }

    public DateOnly DataReferencia { get; set; }

    public Periodo Periodo { get; set; }

    public int ItemCardapioId { get; set; }
    public ItemCardapio ItemCardapio { get; set; } = null!;
}

