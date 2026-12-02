using System.ComponentModel.DataAnnotations;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Datos para modificar una categoría.
/// </summary>
public class ActualizarCategoriaSolicitud
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre de la categoría debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "La descripción no puede superar 250 caracteres.")]
    public string? Descripcion { get; set; }
}
