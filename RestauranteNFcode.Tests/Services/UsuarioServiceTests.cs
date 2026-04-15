using RestauranteNFcode.Models;
using RestauranteNFcode.Services;
using RestauranteNFcode.Tests.Helpers;

namespace RestauranteNFcode.Tests.Services;

public class UsuarioServiceTests
{
    [Fact]
    public async Task RegistrarAsync_DeveCriarPrimeiroUsuarioComoAdminComEnderecoPadrao()
    {
        await using var context = TestDbContextFactory.Create();
        var service = new UsuarioService(context);

        var resultado = await service.RegistrarAsync("Admin", "admin@email.com", "123", null, CancellationToken.None);

        Assert.True(resultado.Sucesso);
        Assert.NotNull(resultado.Usuario);
        Assert.True(resultado.Usuario!.IsAdmin);
        Assert.Single(resultado.Usuario.Enderecos);
    }

    [Fact]
    public async Task RegistrarAsync_DeveBloquearEmailDuplicado()
    {
        await using var context = TestDbContextFactory.Create();
        var service = new UsuarioService(context);

        await service.RegistrarAsync("User", "email@teste.com", "123", null, CancellationToken.None);
        var duplicado = await service.RegistrarAsync("Outro", "EMAIL@TESTE.COM", "456", null, CancellationToken.None);

        Assert.False(duplicado.Sucesso);
        Assert.Null(duplicado.Usuario);
        Assert.Contains("e-mail", duplicado.Erro!);
    }

    [Fact]
    public async Task ValidarLoginAsync_DeveRetornarUsuarioQuandoCredenciaisSaoValidas()
    {
        await using var context = TestDbContextFactory.Create();
        var service = new UsuarioService(context);

        await service.RegistrarAsync("User", "login@teste.com", "senha123", null, CancellationToken.None);
        var usuario = await service.ValidarLoginAsync("login@teste.com", "senha123", CancellationToken.None);

        Assert.NotNull(usuario);
        Assert.Equal("login@teste.com", usuario!.Email);
    }
}
