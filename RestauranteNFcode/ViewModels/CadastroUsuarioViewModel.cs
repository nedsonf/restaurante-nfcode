using System.ComponentModel.DataAnnotations;

namespace RestauranteNFcode.ViewModels;

public class CadastroUsuarioViewModel
{
    [Required]
    [StringLength(120)]
    [Display(Name = "Nome completo")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    [Phone]
    public string? Telefone { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [MinLength(6)]
    public string Senha { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(Senha))]
    [Display(Name = "Confirmar senha")]
    public string ConfirmacaoSenha { get; set; } = string.Empty;
}
