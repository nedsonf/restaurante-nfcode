using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public sealed class SugestoesDoDia
{
    public ItemCardapio? SugestaoAlmoco { get; init; }
    public ItemCardapio? SugestaoJantar { get; init; }

    public ItemCardapio? ObterPorPeriodo(Periodo periodo)
    {
        return periodo == Periodo.Almoço ? SugestaoAlmoco : SugestaoJantar;
    }
}
