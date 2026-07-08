using System.ComponentModel.DataAnnotations;

namespace AhvaPrueba.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string TipoDocumento { get; set; } = "DNI";

    [Required]
    [StringLength(20)]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string NombreCompleto { get; set; } = string.Empty;

    [StringLength(100)]
    public string Cargo { get; set; } = string.Empty;

    [StringLength(100)]
    public string Institucion { get; set; } = string.Empty;

    [StringLength(80)]
    public string Rol { get; set; } = string.Empty;

    [StringLength(80)]
    public string Nacionalidad { get; set; } = "Peruana";

    [StringLength(20)]
    public string Sexo { get; set; } = "Femenino";

    [StringLength(150)]
    public string CorreoPrincipal { get; set; } = string.Empty;

    [StringLength(30)]
    public string TelefonoMovil { get; set; } = string.Empty;

    [StringLength(50)]
    public string TipoContratacion { get; set; } = "CAS";

    public DateTime? FechaNacimiento { get; set; }

    public DateTime? FechaContratacion { get; set; }

    public bool Activo { get; set; } = true;

    public int IntentosFallidos { get; set; } = 0;

    public DateTime? BloqueadoHasta { get; set; }
}
