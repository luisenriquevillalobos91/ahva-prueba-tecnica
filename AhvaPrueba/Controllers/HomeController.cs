using AhvaPrueba.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AhvaPrueba.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Perfil()
    {
        var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

        if (usuarioId == null)
        {
            TempData["SesionExpirada"] = "Su sesión ha expirado debido a inactividad. Por favor, inicie sesión nuevamente.";
            return RedirectToAction("Login", "Auth");
        }

        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId.Value);

        if (usuario == null)
        {
            HttpContext.Session.Clear();
            TempData["SesionExpirada"] = "No se pudo validar la sesión. Inicie sesión nuevamente.";
            return RedirectToAction("Login", "Auth");
        }

        return View(usuario);
    }
}
