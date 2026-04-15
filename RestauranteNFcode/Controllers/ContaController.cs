using Microsoft.AspNetCore.Mvc;
using RestauranteNFcode.Services;
using RestauranteNFcode.ViewModels;

namespace RestauranteNFcode.Controllers;

[Route("conta")]
public class ContaController(IUsuarioService usuarioService) : Controller
{
    [HttpGet("cadastro")]
    public IActionResult Cadastro()
    {
        return View();
    }

    [HttpPost("cadastro")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastro(CadastroUsuarioViewModel viewModel, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var resultado = await usuarioService.RegistrarAsync(
            viewModel.Nome,
            viewModel.Email,
            viewModel.Senha,
            viewModel.Telefone,
            cancellationToken);

        if (!resultado.Sucesso || resultado.Usuario is null)
        {
            ModelState.AddModelError(string.Empty, resultado.Erro ?? "Não foi possível concluir o cadastro.");
            return View(viewModel);
        }

        HttpContext.Session.SetInt32("UsuarioId", resultado.Usuario.Id);
        HttpContext.Session.SetString("UsuarioNome", resultado.Usuario.Nome);
        HttpContext.Session.SetString("IsAdmin", resultado.Usuario.IsAdmin ? "1" : "0");

        return RedirectToAction("Index", "Home");
    }

    [HttpGet("login")]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel viewModel, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var usuario = await usuarioService.ValidarLoginAsync(viewModel.Email, viewModel.Senha, cancellationToken);
        if (usuario is null)
        {
            ModelState.AddModelError(string.Empty, "Credenciais inválidas.");
            return View(viewModel);
        }

        HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
        HttpContext.Session.SetString("UsuarioNome", usuario.Nome);
        HttpContext.Session.SetString("IsAdmin", usuario.IsAdmin ? "1" : "0");

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
