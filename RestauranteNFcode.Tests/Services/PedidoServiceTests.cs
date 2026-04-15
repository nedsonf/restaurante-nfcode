using RestauranteNFcode.Models;
using RestauranteNFcode.Services;

namespace RestauranteNFcode.Tests.Services;

public class PedidoServiceTests
{
    private readonly PedidoService _service = new();

    [Fact]
    public void ValidarItensDoPeriodo_DeveRetornarErro_QuandoNaoHaItens()
    {
        var erros = _service.ValidarItensDoPeriodo(Periodo.Almoço, Array.Empty<ItemCardapio>());

        Assert.Single(erros);
        Assert.Contains("Selecione pelo menos um item", erros.First());
    }

    [Fact]
    public void ValidarItensDoPeriodo_DeveRetornarErro_QuandoExisteItemDeOutroPeriodo()
    {
        var itens = new List<ItemCardapio>
        {
            new() { Id = 1, Nome = "Prato", Preco = 10m, Periodo = Periodo.Jantar }
        };

        var erros = _service.ValidarItensDoPeriodo(Periodo.Almoço, itens);

        Assert.Single(erros);
        Assert.Contains("nao podem conter itens", erros.First());
    }

    [Fact]
    public void CriarSnapshotsItens_DeveAplicarDescontoApenasParaSugestaoDoPeriodo()
    {
        var itens = new List<ItemCardapio>
        {
            new() { Id = 1, Nome = "A", Preco = 50m, Periodo = Periodo.Almoço },
            new() { Id = 2, Nome = "B", Preco = 30m, Periodo = Periodo.Almoço }
        };

        var snapshots = _service.CriarSnapshotsItens(itens, Periodo.Almoço, new HashSet<int> { 1 });

        Assert.Equal(2, snapshots.Count);
        Assert.Equal(40m, snapshots.Single(s => s.ItemCardapioId == 1).PrecoCobrado);
        Assert.Equal(30m, snapshots.Single(s => s.ItemCardapioId == 2).PrecoCobrado);
    }

    [Fact]
    public void CalcularValorFinal_DeveSomarTaxaFixaNoDeliveryProprio()
    {
        var snapshots = new List<PedidoItemSnapshot>
        {
            new() { ItemCardapioId = 1, NomeItem = "A", PrecoOriginal = 20m, PrecoCobrado = 20m }
        };

        var atendimento = new AtendimentoDeliveryProprio { TaxaFixa = 7m, EnderecoEntregaId = 10 };

        var total = _service.CalcularValorFinal(snapshots, Periodo.Almoço, atendimento);

        Assert.Equal(27m, total);
    }

    [Fact]
    public void CalcularValorFinal_DeveAplicarPercentualNoturnoNoDeliveryApp()
    {
        var snapshots = new List<PedidoItemSnapshot>
        {
            new() { ItemCardapioId = 1, NomeItem = "A", PrecoOriginal = 100m, PrecoCobrado = 100m }
        };

        var atendimento = new AtendimentoDeliveryAplicativo
        {
            NomeAplicativo = "iFood",
            TaxaPercentualDiurna = 0.04m,
            TaxaPercentualNoturna = 0.06m
        };

        var total = _service.CalcularValorFinal(snapshots, Periodo.Jantar, atendimento);

        Assert.Equal(106m, total);
    }
}
