using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Pedido sin sus líneas, para el historial. El total está en céntimos de colón.
/// </summary>
public class PedidoResumenRespuesta
{
    public int IdPedido { get; set; }

    public int? IdCliente { get; set; }

    public string? NombreCliente { get; set; }

    public int? IdMesa { get; set; }

    public int? NumeroMesa { get; set; }

    public DateTime FechaPedido { get; set; }

    public EstadoPedido Estado { get; set; }

    public int Total { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>Suma de las cantidades de todas las líneas.</summary>
    public int CantidadProducto { get; set; }
}
