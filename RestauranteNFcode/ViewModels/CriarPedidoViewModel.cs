using System.ComponentModel.DataAnnotations;
using RestauranteNFcode.Models;

namespace RestauranteNFcode.ViewModels;

public class CriarPedidoViewModel
{
    [Display(Name = "Periodo")]
    public Periodo PeriodoPedido { get; set; } = (Periodo)1;

    [Display(Name = "Tipo de atendimento")]
    public TipoAtendimento TipoAtendimento { get; set; } = TipoAtendimento.Presencial;

    [Display(Name = "Itens do pedido")]
    public List<int> ItemIdsSelecionados { get; set; } = [];

    [Display(Name = "Endereco de entrega")]
    public int? EnderecoId { get; set; }

    [Display(Name = "Cadastrar novo endereço")]
    public bool UsarNovoEndereco { get; set; }

    [Display(Name = "Logradouro")]
    [StringLength(140)]
    public string? NovoEnderecoLogradouro { get; set; }

    [Display(Name = "Número")]
    [StringLength(15)]
    public string? NovoEnderecoNumero { get; set; }

    [Display(Name = "Bairro")]
    [StringLength(80)]
    public string? NovoEnderecoBairro { get; set; }

    [Display(Name = "Cidade")]
    [StringLength(80)]
    public string? NovoEnderecoCidade { get; set; }

    [Display(Name = "Estado")]
    [StringLength(2)]
    public string? NovoEnderecoEstado { get; set; }

    [Display(Name = "CEP")]
    [StringLength(8)]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "Informe o CEP com 8 numeros.")]
    public string? NovoEnderecoCep { get; set; }

    [Display(Name = "Complemento")]
    [StringLength(120)]
    public string? NovoEnderecoComplemento { get; set; }

    [Display(Name = "Aplicativo")]
    [StringLength(60)]
    public string? NomeAplicativo { get; set; }

    [Display(Name = "Taxa fixa (delivery proprio)")]
    [Range(0, 100)]
    public decimal TaxaFixaDeliveryProprio { get; set; } = 7.00m;

    [Display(Name = "Observacoes")]
    [StringLength(250)]
    public string? Observacoes { get; set; }

    public decimal TaxaPercentualAppDiurno { get; set; } = 0.04m;
    public decimal TaxaPercentualAppNoturno { get; set; } = 0.06m;

    public IReadOnlyCollection<string> AplicativosParceiros { get; set; } = [];
    public IReadOnlyCollection<ItemCardapio> ItensDisponiveis { get; set; } = [];
    public IReadOnlyCollection<Endereco> EnderecosUsuario { get; set; } = [];
}
