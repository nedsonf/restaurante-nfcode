using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Data;
using RestauranteNFcode.Models;
using RestauranteNFcode.ViewModels;

namespace RestauranteNFcode.Controllers;

public class HomeController(RestauranteDbContext context) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
        if (usuarioId.HasValue && HttpContext.Session.GetString("IsAdmin") != "1")
        {
            var ehAdmin = await context.Usuarios
                .AsNoTracking()
                .Where(usuario => usuario.Id == usuarioId.Value)
                .Select(usuario => usuario.IsAdmin)
                .FirstOrDefaultAsync(cancellationToken);

            if (ehAdmin)
            {
                HttpContext.Session.SetString("IsAdmin", "1");
            }
        }

        var itens = await context.ItensCardapio
            .AsNoTracking()
            .Where(item => item.Ativo)
            .OrderBy(item => item.Periodo)
            .ThenBy(item => item.Nome)
            .ToListAsync(cancellationToken);

        var sugestoesHojeIds = await context.SugestoesDoDia
            .AsNoTracking()
            .Where(s => s.DataReferencia == DateOnly.FromDateTime(DateTime.Today))
            .Select(s => s.ItemCardapioId)
            .ToListAsync(cancellationToken);

        var sugestoesHojeSet = sugestoesHojeIds.ToHashSet();
        foreach (var item in itens)
        {
            item.SugestaoDoChefe = sugestoesHojeSet.Contains(item.Id);
        }

        var viewModel = new HomeIndexViewModel
        {
            ItensAlmoco = itens.Where(item => (int)item.Periodo == 1).ToList(),
            ItensJantar = itens.Where(item => (int)item.Periodo == 2).ToList()
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
