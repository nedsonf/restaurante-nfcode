using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestauranteNFcode.Models;

public class Endereco
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    [Required]
    [StringLength(140)]
    public string Logradouro { get; set; } = string.Empty;

    [Required]
    [StringLength(15)]
    public string Numero { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Bairro { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Cidade { get; set; } = string.Empty;

    [Required]
    [StringLength(2)]
    public string Estado { get; set; } = string.Empty;

    [Required]
    [StringLength(9)]
    public string Cep { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Complemento { get; set; }

    public bool Principal { get; set; }

    [NotMapped]
    public string EnderecoCompleto =>
        $"{Logradouro}, {Numero} - {Bairro}, {Cidade}/{Estado}, CEP {Cep}";
}
