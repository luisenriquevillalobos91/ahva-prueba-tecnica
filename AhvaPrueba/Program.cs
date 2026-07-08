using AhvaPrueba.Data;
using AhvaPrueba.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".AhvaPrueba.Session";
});

var app = builder.Build();

SeedDatabase(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Auth/Login");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Bienvenida}/{id?}");

app.Run();

static void SeedDatabase(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

    if (!db.Usuarios.Any())
    {
        db.Usuarios.Add(new Usuario
        {
            TipoDocumento = "DNI",
            NumeroDocumento = "46844596",
            Password = "123456",
            NombreCompleto = "Mendoza Quispe, July Camila",
            Cargo = "Administrador de Recursos",
            Institucion = "011 Ministerio de Salud",
            Rol = "Operador",
            Nacionalidad = "Peruana",
            Sexo = "Femenino",
            CorreoPrincipal = "test@minsa.gob.pe",
            TelefonoMovil = "+51 999 999 999",
            TipoContratacion = "CAS",
            FechaNacimiento = new DateTime(1944, 4, 1),
            FechaContratacion = new DateTime(2015, 3, 9),
            Activo = true
        });

        db.SaveChanges();
    }
}
