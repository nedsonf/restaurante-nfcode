using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public interface ICardapioService
{
    decimal AplicarDescontoSeSugestao(ItemCardapio item, Periodo periodoDoPedido);
}
