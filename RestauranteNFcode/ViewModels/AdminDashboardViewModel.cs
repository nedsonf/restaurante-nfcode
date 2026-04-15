using System.ComponentModel.DataAnnotations;

using RestauranteNFcode.Models;

namespace RestauranteNFcode.ViewModels;

public record FaturamentoPorTipoViewModel(string Tipo, decimal ValorTotal);

public record ItemMaisVendidoViewModel(string Nome, bool SugestaoDoChefe, int Quantidade, decimal ValorTotal);
public record OpcaoSugestaoViewModel(int Id, string Nome);

public class AdminDashboardViewModel
{
    public const int LimiteAtivosPorPeriodo = 20;

    [DataType(DataType.Date)]
    public DateTime DataInicio { get; set; }

    [DataType(DataType.Date)]
    public DateTime DataFim { get; set; }

    [DataType(DataType.Date)]
    public DateTime DataSugestao { get; set; }

    [Range(1, 2)]
    public int PeriodoConfiguracaoSelecionado { get; set; } = 1;

    [DataType(DataType.Time)]
    public TimeOnly HoraInicioReservaAlmoco { get; set; } = new(11, 0);

    [DataType(DataType.Time)]
    public TimeOnly HoraFimReservaAlmoco { get; set; } = new(14, 0);

    [Range(5, 120)]
    public int IntervaloReservaAlmocoMinutos { get; set; } = 30;

    [DataType(DataType.Time)]
    public TimeOnly HoraInicioReservaJantar { get; set; } = new(18, 0);

    [DataType(DataType.Time)]
    public TimeOnly HoraFimReservaJantar { get; set; } = new(22, 0);

    [Range(5, 120)]
    public int IntervaloReservaJantarMinutos { get; set; } = 30;

    public int? SugestaoAlmocoId { get; set; }
    public int? SugestaoJantarId { get; set; }
    public int QuantidadeAtivosAlmoco { get; set; }
    public int QuantidadeAtivosJantar { get; set; }

    public IReadOnlyCollection<OpcaoSugestaoViewModel> OpcoesAlmoco { get; set; } = Array.Empty<OpcaoSugestaoViewModel>();
    public IReadOnlyCollection<OpcaoSugestaoViewModel> OpcoesJantar { get; set; } = Array.Empty<OpcaoSugestaoViewModel>();

    public IReadOnlyCollection<FaturamentoPorTipoViewModel> FaturamentoPorTipo { get; set; } = Array.Empty<FaturamentoPorTipoViewModel>();
    public IReadOnlyCollection<ItemMaisVendidoViewModel> ItensMaisVendidos { get; set; } = Array.Empty<ItemMaisVendidoViewModel>();

    public IReadOnlyCollection<ItemCardapio> ItensAlmoco { get; set; } = Array.Empty<ItemCardapio>();
    public IReadOnlyCollection<ItemCardapio> ItensJantar { get; set; } = Array.Empty<ItemCardapio>();
    public IReadOnlyCollection<Pedido> PedidosRecentes { get; set; } = Array.Empty<Pedido>();
    public IReadOnlyCollection<Reserva> ReservasRecentes { get; set; } = Array.Empty<Reserva>();
}
