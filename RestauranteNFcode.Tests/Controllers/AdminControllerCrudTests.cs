using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Controllers;
using RestauranteNFcode.Models;
using RestauranteNFcode.Tests.Helpers;

namespace RestauranteNFcode.Tests.Controllers;

public class AdminControllerCrudTests
{
    [Fact]
    public async Task AdicionarPrato_DeveCadastrarNovoPratoQuandoAdmin()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Admin", Email = "admin@x.com", SenhaHash = "hash", IsAdmin = true });
        var itemParaDesativar = await context.ItensCardapio.FirstAsync(i => i.Periodo == Periodo.Almoço && i.Ativo);
        itemParaDesativar.Ativo = false;
        await context.SaveChangesAsync();

        var controller = new AdminController(context);
        ControllerTestHelper.SetupControllerSession(controller, 1, admin: true);

        var result = await controller.AdicionarPrato(DateTime.Today, "Prato Novo", "Desc", "19,90", 1, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Dashboard", redirect.ActionName);
        Assert.True(context.ItensCardapio.Any(i => i.Nome == "Prato Novo" && i.Ativo && i.Periodo == Periodo.Almoço));
    }

    [Fact]
    public async Task EditarPrato_DeveAtualizarCamposDoPrato()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Admin", Email = "admin@x.com", SenhaHash = "hash", IsAdmin = true });
        await context.SaveChangesAsync();
        var item = await context.ItensCardapio.FirstAsync(i => i.Periodo == Periodo.Almoço && i.Ativo);

        var controller = new AdminController(context);
        ControllerTestHelper.SetupControllerSession(controller, 1, admin: true);

        var result = await controller.EditarPrato(
            DateTime.Today,
            item.Id,
            "Novo Nome",
            "Nova descrição",
            "25,50",
            1,
            pratoDoChefe: true,
            pratoAtivo: true,
            CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(result);
        var atualizado = await context.ItensCardapio.FindAsync(item.Id);
        Assert.NotNull(atualizado);
        Assert.Equal("Novo Nome", atualizado!.Nome);
        Assert.Equal(25.50m, atualizado.Preco);
        Assert.Equal(Periodo.Almoço, atualizado.Periodo);
        Assert.True(atualizado.SugestaoDoChefe);
        Assert.True(await context.SugestoesDoDia.AnyAsync(s =>
            s.DataReferencia == DateOnly.FromDateTime(DateTime.Today)
            && s.Periodo == Periodo.Almoço
            && s.ItemCardapioId == item.Id));
    }

    [Fact]
    public async Task RemoverPrato_DeveApenasDesativarPrato()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Admin", Email = "admin@x.com", SenhaHash = "hash", IsAdmin = true });
        var item = new ItemCardapio { Id = 901, Nome = "Ativo", Preco = 10m, Periodo = Periodo.Almoço, Ativo = true, SugestaoDoChefe = true };
        context.ItensCardapio.Add(item);
        await context.SaveChangesAsync();

        var controller = new AdminController(context);
        ControllerTestHelper.SetupControllerSession(controller, 1, admin: true);

        var result = await controller.RemoverPrato(DateTime.Today, item.Id, CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(result);
        var atualizado = await context.ItensCardapio.FindAsync(item.Id);
        Assert.NotNull(atualizado);
        Assert.False(atualizado!.Ativo);
        Assert.False(atualizado.SugestaoDoChefe);
    }

    [Fact]
    public async Task EditarPrato_DesmarcandoPratoDoChefe_DeveRemoverSugestaoDoDia()
    {
        await using var context = TestDbContextFactory.Create();
        context.Usuarios.Add(new Usuario { Id = 1, Nome = "Admin", Email = "admin@x.com", SenhaHash = "hash", IsAdmin = true });
        await context.SaveChangesAsync();
        var item = await context.ItensCardapio.FirstAsync(i => i.Periodo == Periodo.Almoço && i.Ativo);
        context.SugestoesDoDia.Add(new SugestaoDoDia
        {
            DataReferencia = DateOnly.FromDateTime(DateTime.Today),
            Periodo = Periodo.Almoço,
            ItemCardapioId = item.Id
        });
        await context.SaveChangesAsync();

        var controller = new AdminController(context);
        ControllerTestHelper.SetupControllerSession(controller, 1, admin: true);

        var result = await controller.EditarPrato(
            DateTime.Today,
            item.Id,
            item.Nome,
            item.Descricao,
            item.Preco.ToString("0.00"),
            1,
            pratoDoChefe: false,
            pratoAtivo: true,
            CancellationToken.None);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.False(await context.SugestoesDoDia.AnyAsync(s =>
            s.DataReferencia == DateOnly.FromDateTime(DateTime.Today)
            && s.Periodo == Periodo.Almoço
            && s.ItemCardapioId == item.Id));
    }
}
