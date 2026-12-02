namespace GestionRestaurante.DTOs;

/// <summary>
/// Producto devuelto por la API. El precio está en céntimos de colón.
/// </summary>
public class ProductoRespuesta
{
    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } = string.Empty;

    public bool CategoriaEsActiva { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public int Precio { get; set; }

    public bool EsActivo { get; set; }

    /// <summary>Verdadero si el producto y su categoría están activos, es decir, si se puede agregar a un pedido.</summary>
    public bool DisponibleParaPedido { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }
}
