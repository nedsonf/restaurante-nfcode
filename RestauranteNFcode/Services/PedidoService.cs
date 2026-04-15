using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public class PedidoService : IPedidoService
{
    private const decimal PercentualDescontoSugestao = 0.20m;

    public IReadOnlyCollection<string> ValidarItensDoPeriodo(Periodo periodoPedido, IReadOnlyCollection<ItemCardapio> itensSelecionados)
    {
        var erros = new List<string>();

        if (itensSelecionados.Count == 0)
        {
            erros.Add("Selecione pelo menos um item para montar o pedido.");
            return erros;
        }

        if (itensSelecionados.Any(item => item.Periodo != periodoPedido))
        {
            var periodoInvalido = (int)periodoPedido == 1 ? "jantar" : "almoco";
            erros.Add($"Pedidos de {periodoPedido} nao podem conter itens de {periodoInvalido}.");
        }

        return erros;
    }

    public IReadOnlyCollection<PedidoItemSnapshot> CriarSnapshotsItens(
        IReadOnlyCollection<ItemCardapio> itensSelecionados,
        Periodo periodoPedido,
        IReadOnlySet<int> itensSugestaoDoDiaIds)
    {
        return itensSelecionados.Select(item =>
        {
            var precoCobrado = CalcularPrecoCobrado(item, periodoPedido, itensSugestaoDoDiaIds);
            return new PedidoItemSnapshot
            {
                ItemCardapioId = item.Id,
                NomeItem = item.Nome,
                PrecoOriginal = item.Preco,
                PrecoCobrado = precoCobrado,
                TeveDescontoChef = precoCobrado < item.Preco
            };
        }).ToList();
    }

    public Task<decimal> CalcularSubtotalComDescontoAsync(
        IReadOnlyCollection<ItemCardapio> itensSelecionados,
        Periodo periodoPedido,
        IReadOnlySet<int> itensSugestaoDoDiaIds,
        CancellationToken cancellationToken = default)
    {
        var subtotal = itensSelecionados.Sum(item => CalcularPrecoCobrado(item, periodoPedido, itensSugestaoDoDiaIds));
        return Task.FromResult(Math.Round(subtotal, 2));
    }

    public decimal CalcularSubtotalComDesconto(IReadOnlyCollection<PedidoItemSnapshot> itensSnapshot)
    {
        return Math.Round(itensSnapshot.Sum(item => item.PrecoCobrado), 2);
    }

    public async Task<decimal> CalcularValorFinalAsync(
        IReadOnlyCollection<ItemCardapio> itensSelecionados,
        Periodo periodoPedido,
        IReadOnlySet<int> itensSugestaoDoDiaIds,
        Atendimento atendimento,
        CancellationToken cancellationToken = default)
    {
        var subtotal = await CalcularSubtotalComDescontoAsync(itensSelecionados, periodoPedido, itensSugestaoDoDiaIds, cancellationToken);
        var taxaEntrega = atendimento is AtendimentoDeliveryAplicativo deliveryApp
            ? subtotal * ((int)periodoPedido == 2 ? deliveryApp.TaxaPercentualNoturna : deliveryApp.TaxaPercentualDiurna)
            : atendimento.CalcularTaxaEntrega(subtotal, DateTime.Now);

        return Math.Round(subtotal + taxaEntrega, 2);
    }

    public decimal CalcularValorFinal(
        IReadOnlyCollection<PedidoItemSnapshot> itensSnapshot,
        Periodo periodoPedido,
        Atendimento atendimento)
    {
        var subtotal = CalcularSubtotalComDesconto(itensSnapshot);
        var taxaEntrega = atendimento is AtendimentoDeliveryAplicativo deliveryApp
            ? subtotal * ((int)periodoPedido == 2 ? deliveryApp.TaxaPercentualNoturna : deliveryApp.TaxaPercentualDiurna)
            : atendimento.CalcularTaxaEntrega(subtotal, DateTime.Now);

        return Math.Round(subtotal + taxaEntrega, 2);
    }

    private static decimal CalcularPrecoCobrado(
        ItemCardapio item,
        Periodo periodoPedido,
        IReadOnlySet<int> itensSugestaoDoDiaIds)
    {
        var aplicaDesconto = item.Periodo == periodoPedido && itensSugestaoDoDiaIds.Contains(item.Id);
        if (!aplicaDesconto)
        {
            return item.Preco;
        }

        var desconto = item.Preco * PercentualDescontoSugestao;
        return Math.Round(item.Preco - desconto, 2);
    }
}
