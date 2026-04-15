using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public interface IPedidoService
{
    IReadOnlyCollection<string> ValidarItensDoPeriodo(Periodo periodoPedido, IReadOnlyCollection<ItemCardapio> itensSelecionados);
    IReadOnlyCollection<PedidoItemSnapshot> CriarSnapshotsItens(
        IReadOnlyCollection<ItemCardapio> itensSelecionados,
        Periodo periodoPedido,
        IReadOnlySet<int> itensSugestaoDoDiaIds);
    Task<decimal> CalcularSubtotalComDescontoAsync(
        IReadOnlyCollection<ItemCardapio> itensSelecionados,
        Periodo periodoPedido,
        IReadOnlySet<int> itensSugestaoDoDiaIds,
        CancellationToken cancellationToken = default);
    decimal CalcularSubtotalComDesconto(IReadOnlyCollection<PedidoItemSnapshot> itensSnapshot);
    Task<decimal> CalcularValorFinalAsync(
        IReadOnlyCollection<ItemCardapio> itensSelecionados,
        Periodo periodoPedido,
        IReadOnlySet<int> itensSugestaoDoDiaIds,
        Atendimento atendimento,
        CancellationToken cancellationToken = default);
    decimal CalcularValorFinal(
        IReadOnlyCollection<PedidoItemSnapshot> itensSnapshot,
        Periodo periodoPedido,
        Atendimento atendimento);
}
