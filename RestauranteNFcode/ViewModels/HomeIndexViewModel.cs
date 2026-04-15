using RestauranteNFcode.Models;

namespace RestauranteNFcode.ViewModels;

public class HomeIndexViewModel
{
    public IReadOnlyCollection<ItemCardapio> ItensAlmoco { get; init; } = [];
    public IReadOnlyCollection<ItemCardapio> ItensJantar { get; init; } = [];
}
