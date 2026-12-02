using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Datos para registrar un producto. El precio va en céntimos de colón (₡3 500,00 = 350000).
/// </summary>
public class CrearProductoSolicitud
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
    public int IdCategoria { get; set; }

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre del producto debe tener entre 2 y 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "La descripción no puede superar 250 caracteres.")]
    public string? Descripcion { get; set; }

    [Range(ReglaNegocio.PrecioMinimo, int.MaxValue, ErrorMessage = "El precio debe ser mayor que cero.")]
    public int Precio { get; set; }
}
