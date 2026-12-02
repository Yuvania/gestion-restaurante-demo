using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Producto que se agrega a un pedido. El precio no se envía: lo toma el backend del producto.
/// </summary>
public class AgregarDetallePedidoSolicitud
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido.")]
    public int IdProducto { get; set; }

    [Range(ReglaNegocio.CantidadMinima, ReglaNegocio.CantidadMaxima, ErrorMessage = "La cantidad debe ser mayor que cero y no superar 999.")]
    public int Cantidad { get; set; }

    [StringLength(250, ErrorMessage = "Las observaciones del producto no pueden superar 250 caracteres.")]
    public string? Observaciones { get; set; }
}
