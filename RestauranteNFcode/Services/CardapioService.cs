using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public class CardapioService : ICardapioService
{
    private const decimal PercentualDescontoSugestao = 0.20m;

    public decimal AplicarDescontoSeSugestao(ItemCardapio item, Periodo periodoDoPedido)
    {
        var deveAplicarDesconto = item.SugestaoDoChefe && item.Periodo == periodoDoPedido;
        if (!deveAplicarDesconto)
        {
            return item.Preco;
        }

        var valorComDesconto = item.Preco - (item.Preco * PercentualDescontoSugestao);
        return Math.Round(valorComDesconto, 2);
    }
}
