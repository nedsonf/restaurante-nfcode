using System.ComponentModel.DataAnnotations;

namespace RestauranteNFcode.ViewModels;

public class ReservaViewModel
{
    [Required]
    [Display(Name = "Data da reserva")]
    [DataType(DataType.Date)]
    public DateTime DataReserva { get; set; } = DateTime.Today.AddDays(1);

    [Required]
    [Display(Name = "Horario selecionado")]
    public string HoraSelecionada { get; set; } = "19:00";

    [Required]
    public string PeriodoSelecionado { get; set; } = "noite";

    [Required]
    [Display(Name = "Data e hora da reserva")]
    [DataType(DataType.DateTime)]
    public DateTime DataHoraReserva { get; set; } = DateTime.Today.AddDays(1).AddHours(19);

    [Required]
    [Range(1, 40)]
    [Display(Name = "Mesa")]
    public int? NumeroMesa { get; set; }

    [Required]
    [Range(1, 12)]
    [Display(Name = "Quantidade de pessoas")]
    public int QuantidadePessoas { get; set; } = 2;

    [StringLength(200)]
    [Display(Name = "Observacoes")]
    public string? Observacoes { get; set; }

    public string HoraInicioDia { get; set; } = "11:00";
    public string HoraFimDia { get; set; } = "14:00";
    public string HoraInicioNoite { get; set; } = "18:00";
    public string HoraFimNoite { get; set; } = "22:00";
    public IReadOnlyCollection<string> HorariosDisponiveis { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> HorariosDia { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<string> HorariosNoite { get; set; } = Array.Empty<string>();
    public IReadOnlyCollection<int> MesasOcupadas { get; set; } = Array.Empty<int>();
    public IReadOnlyCollection<MesaMapaViewModel> MapaMesas { get; set; } = Array.Empty<MesaMapaViewModel>();
}
