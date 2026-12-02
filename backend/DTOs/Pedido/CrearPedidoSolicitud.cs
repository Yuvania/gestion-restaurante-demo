using System.ComponentModel.DataAnnotations;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Datos para registrar un pedido. Cliente y mesa son opcionales; debe incluir al menos un producto.
/// </summary>
public class CrearPedidoSolicitud
{
    public int? IdCliente { get; set; }

    public int? IdMesa { get; set; }

    [StringLength(500, ErrorMessage = "Las observaciones no pueden superar 500 caracteres.")]
    public string? Observaciones { get; set; }

    [Required(ErrorMessage = "El pedido debe incluir al menos un producto.")]
    [MinLength(1, ErrorMessage = "El pedido debe incluir al menos un producto.")]
    public List<AgregarDetallePedidoSolicitud> ListaDetalle { get; set; } = new();
}
