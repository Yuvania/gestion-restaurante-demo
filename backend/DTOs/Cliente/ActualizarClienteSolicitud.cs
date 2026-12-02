using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Datos para modificar un cliente.
/// </summary>
public class ActualizarClienteSolicitud
{
    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "El primer apellido no puede superar 100 caracteres.")]
    public string? PrimerApellido { get; set; }

    [StringLength(100, ErrorMessage = "El segundo apellido no puede superar 100 caracteres.")]
    public string? SegundoApellido { get; set; }

    [RegularExpression(ReglaNegocio.PatronTelefono, ErrorMessage = "El teléfono debe tener 8 dígitos, sin guiones ni espacios.")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
    [StringLength(150, ErrorMessage = "El correo electrónico no puede superar 150 caracteres.")]
    public string? CorreoElectronico { get; set; }
}
