using AhvaPrueba.Data;
using AhvaPrueba.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AhvaPrueba.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetInt32("UsuarioId") != null)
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
            ModelState.AddModelError(nameof(model.Password), "Contraseña incorrecta");
            return View(model);
        }

        if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta.Value > DateTime.Now)
        {
            return RedirectToAction(nameof(Bloqueada));
        }

        if (!usuario.Activo)
        {
            ModelState.AddModelError(string.Empty, "La cuenta no se encuentra activa.");
            return View(model);
        }

        if (usuario.Password != model.Password)
        {
            usuario.IntentosFallidos++;

            if (usuario.IntentosFallidos >= 5)
            {
                usuario.BloqueadoHasta = DateTime.Now.AddMinutes(15);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Bloqueada));
            }

            await _context.SaveChangesAsync();

            ModelState.AddModelError(nameof(model.Usuario), "Usuario incorrecto");
            ModelState.AddModelError(nameof(model.Password), "Contraseña incorrecta");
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
    public IActionResult Bienvenida()
    {
        return View();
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
