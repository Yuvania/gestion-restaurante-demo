using System.ComponentModel.DataAnnotations;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Datos generales de un pedido que se pueden modificar mientras esté activo.
/// </summary>
public class ActualizarPedidoSolicitud
{
    public int? IdCliente { get; set; }

    [StringLength(500, ErrorMessage = "Las observaciones no pueden superar 500 caracteres.")]
    public string? Observaciones { get; set; }
}
