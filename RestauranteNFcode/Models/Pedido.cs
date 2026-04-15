using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RestauranteNFcode.Models;

public class Pedido
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public Periodo PeriodoPedido { get; set; }

    public StatusPedido Status { get; set; } = StatusPedido.Recebido;

    public DateTime CriadoEm { get; set; } = DateTime.Now;

    [StringLength(300)]
    public string? Observacoes { get; set; }

    [Precision(10, 2)]
    public decimal ValorSubtotal { get; set; }

    [Precision(10, 2)]
    public decimal ValorTaxaEntrega { get; set; }

    [Precision(10, 2)]
    public decimal ValorTotal { get; set; }

    public ICollection<ItemCardapio> ItensCardapio { get; set; } = [];
    public ICollection<PedidoItemSnapshot> ItensSnapshot { get; set; } = [];

    public Atendimento Atendimento { get; set; } = null!;
}
