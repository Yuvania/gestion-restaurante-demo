namespace GestionRestaurante.DTOs;

/// <summary>
/// Línea de un pedido. Importes en céntimos de colón.
/// </summary>
public class DetallePedidoRespuesta
{
    public int IdDetallePedido { get; set; }

    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public int PrecioUnitario { get; set; }

    public int Subtotal { get; set; }

    public string? Observaciones { get; set; }
}
