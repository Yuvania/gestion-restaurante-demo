using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Nuevo precio de un producto, en céntimos de colón.
/// No afecta los pedidos ya registrados: cada detalle conserva su precio unitario.
/// </summary>
public class ActualizarPrecioSolicitud
{
    [Range(ReglaNegocio.PrecioMinimo, int.MaxValue, ErrorMessage = "El precio debe ser mayor que cero.")]
    public int Precio { get; set; }
}
