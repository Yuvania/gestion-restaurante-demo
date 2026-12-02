namespace GestionRestaurante.DTOs;

/// <summary>
/// Producto con su cantidad vendida en pedidos completados. Importe en céntimos de colón.
/// </summary>
public class ProductoMasVendidoRespuesta
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = string.Empty;

    public string NombreCategoria { get; set; } = string.Empty;

    public int CantidadVendida { get; set; }

    public long IngresoTotal { get; set; }
}
