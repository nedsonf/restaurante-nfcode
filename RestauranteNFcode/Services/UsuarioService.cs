using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Data;
using RestauranteNFcode.Models;

namespace RestauranteNFcode.Services;

public class UsuarioService(RestauranteDbContext context) : IUsuarioService
{
    public async Task<(bool Sucesso, string? Erro, Usuario? Usuario)> RegistrarAsync(
        string nome,
        string email,
        string senha,
        string? telefone,
        CancellationToken cancellationToken = default)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();

        var emailExiste = await context.Usuarios.AnyAsync(
            usuario => usuario.Email.ToLower() == emailNormalizado,
            cancellationToken);

        if (emailExiste)
        {
            return (false, "Já existe um usuário cadastrado com este e-mail.", null);
        }

        var usuario = new Usuario
        {
            Nome = nome.Trim(),
            Email = emailNormalizado,
            SenhaHash = GerarHash(senha),
            Telefone = string.IsNullOrWhiteSpace(telefone) ? null : telefone.Trim(),
            IsAdmin = !await context.Usuarios.AnyAsync(cancellationToken) // primeiro usuário vira admin
        };

        // Endereço inicial de exemplo para permitir pedidos de delivery próprio no fluxo inicial.
        usuario.Enderecos.Add(new Endereco
        {
            Logradouro = "Rua Exemplo",
            Numero = "100",
            Bairro = "Centro",
            Cidade = "São Paulo",
            Estado = "SP",
            Cep = "01000-000",
            Principal = true
        });

        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync(cancellationToken);

        return (true, null, usuario);
    }

    public async Task<Usuario?> ValidarLoginAsync(string email, string senha, CancellationToken cancellationToken = default)
    {
        var emailNormalizado = email.Trim().ToLowerInvariant();
        var senhaHash = GerarHash(senha);

        return await context.Usuarios
            .Include(usuario => usuario.Enderecos)
            .FirstOrDefaultAsync(
                usuario => usuario.Email.ToLower() == emailNormalizado && usuario.SenhaHash == senhaHash,
                cancellationToken);
    }

    public async Task<Usuario?> ObterPorIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        return await context.Usuarios
            .Include(usuario => usuario.Enderecos)
            .FirstOrDefaultAsync(usuario => usuario.Id == usuarioId, cancellationToken);
    }

    private static string GerarHash(string texto)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
        return Convert.ToHexString(bytes);
    }
}
