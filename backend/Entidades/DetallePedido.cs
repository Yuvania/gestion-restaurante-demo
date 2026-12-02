namespace GestionRestaurante.Entidades;

/// <summary>
/// Línea de un pedido. Guarda el precio unitario del momento en que se agregó el producto,
/// para que el historial no cambie si después se actualiza el precio. Tabla: DetallePedido.
/// </summary>
public class DetallePedido
{
    public int IdDetallePedido { get; set; }

    public int IdPedido { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    /// <summary>Precio del producto, en céntimos, al momento de agregarlo al pedido.</summary>
    public int PrecioUnitario { get; set; }

    /// <summary>Cantidad × PrecioUnitario, en céntimos.</summary>
    public int Subtotal { get; set; }

    public string? Observaciones { get; set; }

    public Pedido Pedido { get; set; } = null!;

    public Producto Producto { get; set; } = null!;
}
