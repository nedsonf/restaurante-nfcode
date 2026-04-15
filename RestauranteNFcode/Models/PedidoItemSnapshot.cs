using Microsoft.EntityFrameworkCore;

namespace RestauranteNFcode.Models;

public class PedidoItemSnapshot
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public Pedido Pedido { get; set; } = null!;

    public int ItemCardapioId { get; set; }

    public string NomeItem { get; set; } = string.Empty;

    [Precision(10, 2)]
    public decimal PrecoOriginal { get; set; }

    [Precision(10, 2)]
    public decimal PrecoCobrado { get; set; }

    public bool TeveDescontoChef { get; set; }
}
