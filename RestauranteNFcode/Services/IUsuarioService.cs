using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public interface IUsuarioService
{
    Task<(bool Sucesso, string? Erro, Usuario? Usuario)> RegistrarAsync(
        string nome,
        string email,
        string senha,
        string? telefone,
        CancellationToken cancellationToken = default);

    Task<Usuario?> ValidarLoginAsync(string email, string senha, CancellationToken cancellationToken = default);
    Task<Usuario?> ObterPorIdAsync(int usuarioId, CancellationToken cancellationToken = default);
}
