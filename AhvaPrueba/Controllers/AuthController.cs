using AhvaPrueba.Data;
using AhvaPrueba.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AhvaPrueba.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _context;
    private const int MaxIntentos = 3;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Bienvenida()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (TempData["ForzarLogin"] == null && HttpContext.Session.GetInt32("UsuarioId") != null)
        {
            return RedirectToAction("Perfil", "Home");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.TipoDocumento == model.TipoDocumento &&
                u.NumeroDocumento == model.Usuario);

        if (usuario == null)
        {
            ModelState.AddModelError(nameof(model.Usuario), "Usuario incorrecto");
            return View(model);
        }

        if (usuario.BloqueadoHasta.HasValue)
        {
            if (usuario.BloqueadoHasta.Value > DateTime.Now)
            {
                return RedirectToAction(nameof(Bloqueada));
            }

            usuario.BloqueadoHasta = null;
            usuario.IntentosFallidos = 0;
            await _context.SaveChangesAsync();
        }

        if (!usuario.Activo)
        {
            ModelState.AddModelError(nameof(model.Usuario), "La cuenta no se encuentra activa.");
            return View(model);
        }

        if (usuario.Password != model.Password)
        {
            usuario.IntentosFallidos++;

            if (usuario.IntentosFallidos >= MaxIntentos)
            {
                usuario.BloqueadoHasta = DateTime.Now.AddMinutes(1);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Bloqueada));
            }

            await _context.SaveChangesAsync();

            var intentosRestantes = MaxIntentos - usuario.IntentosFallidos;
            var textoIntentos = intentosRestantes == 1
                ? "Te queda 1 intento."
                : $"Te quedan {intentosRestantes} intentos.";

            ModelState.AddModelError(
                nameof(model.Password),
                $"Contraseña incorrecta. {textoIntentos}"
            );

            return View(model);
        }

        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;
        await _context.SaveChangesAsync();

        HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
        HttpContext.Session.SetString("UsuarioNombre", usuario.NombreCompleto);
        HttpContext.Session.SetString("UsuarioRol", usuario.Rol);

        return RedirectToAction("Perfil", "Home");
    }

    [HttpGet]
    public IActionResult SessionExpired()
    {
        HttpContext.Session.Clear();
        TempData["SesionExpirada"] = "Su sesión ha expirado debido a inactividad. Por favor, inicie sesión nuevamente.";
        TempData["ForzarLogin"] = true;

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Bloqueada()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
