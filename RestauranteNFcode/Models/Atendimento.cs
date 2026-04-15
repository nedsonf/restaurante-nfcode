using System.ComponentModel.DataAnnotations;

namespace RestauranteNFcode.Models;

public abstract class Atendimento
{
    public int Id { get; set; }

    public DateTime DataSolicitacao { get; set; } = DateTime.Now;

    [StringLength(250)]
    public string? Observacoes { get; set; }

    public int PedidoId { get; set; }
    public Pedido Pedido { get; set; } = null!;

    public abstract TipoAtendimento TipoAtendimento { get; }

    public abstract decimal CalcularTaxaEntrega(decimal subtotalComDesconto, DateTime horarioAtual);
}
