namespace GestionRestaurante.Entidades;

/// <summary>
/// Producto del menú. El precio se guarda como entero en céntimos de colón. Tabla: Producto.
/// </summary>
public class Producto
{
    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    /// <summary>Precio en céntimos de colón (₡1 = 100). Debe ser mayor que cero.</summary>
    public int Precio { get; set; }

    public bool EsActivo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public Categoria Categoria { get; set; } = null!;

    public ICollection<DetallePedido> ListaDetallePedido { get; set; } = new List<DetallePedido>();
}
