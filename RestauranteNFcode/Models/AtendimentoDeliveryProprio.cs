using Microsoft.EntityFrameworkCore;

namespace RestauranteNFcode.Models;

public class AtendimentoDeliveryProprio : Atendimento
{
    [Precision(10, 2)]
    public decimal TaxaFixa { get; set; } = 7.00m;

    public int EnderecoEntregaId { get; set; }
    public Endereco EnderecoEntrega { get; set; } = null!;

    public override TipoAtendimento TipoAtendimento => TipoAtendimento.DeliveryProprio;

    public override decimal CalcularTaxaEntrega(decimal subtotalComDesconto, DateTime horarioAtual)
    {
        return TaxaFixa;
    }
}
