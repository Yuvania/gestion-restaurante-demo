using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Nueva cantidad (y observaciones) de una línea del pedido.
/// </summary>
public class ActualizarDetallePedidoSolicitud
{
    [Range(ReglaNegocio.CantidadMinima, ReglaNegocio.CantidadMaxima, ErrorMessage = "La cantidad debe ser mayor que cero y no superar 999.")]
    public int Cantidad { get; set; }

    [StringLength(250, ErrorMessage = "Las observaciones del producto no pueden superar 250 caracteres.")]
    public string? Observaciones { get; set; }
}
