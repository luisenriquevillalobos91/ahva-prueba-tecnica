using System.ComponentModel.DataAnnotations;

namespace AhvaPrueba.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Seleccione el tipo de documento")]
    public string TipoDocumento { get; set; } = "DNI";

    [Required(ErrorMessage = "Ingrese su usuario")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese su contraseña")]
    public string Password { get; set; } = string.Empty;
}
