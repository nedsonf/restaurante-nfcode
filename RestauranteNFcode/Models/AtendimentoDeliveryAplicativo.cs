using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RestauranteNFcode.Models;

public class AtendimentoDeliveryAplicativo : Atendimento
{
    [Required]
    [StringLength(60)]
    public string NomeAplicativo { get; set; } = "iFood";

    [Precision(5, 4)]
    public decimal TaxaPercentualDiurna { get; set; } = 0.04m;

    [Precision(5, 4)]
    public decimal TaxaPercentualNoturna { get; set; } = 0.06m;

    public int? EnderecoEntregaAppId { get; set; }
    public Endereco? EnderecoEntregaApp { get; set; }

    public override TipoAtendimento TipoAtendimento => TipoAtendimento.DeliveryAplicativo;

    public override decimal CalcularTaxaEntrega(decimal subtotalComDesconto, DateTime horarioAtual)
    {
        var percentual = EhPeriodoNoturno(horarioAtual) ? TaxaPercentualNoturna : TaxaPercentualDiurna;
        return subtotalComDesconto * percentual;
    }

    private static bool EhPeriodoNoturno(DateTime horarioAtual)
    {
        return horarioAtual.Hour >= 18 || horarioAtual.Hour < 6;
    }
}
