namespace RestauranteNFcode.Models;

public class AtendimentoPresencial : Atendimento
{
    public override TipoAtendimento TipoAtendimento => TipoAtendimento.Presencial;

    public override decimal CalcularTaxaEntrega(decimal subtotalComDesconto, DateTime horarioAtual)
    {
        return 0m;
    }
}
