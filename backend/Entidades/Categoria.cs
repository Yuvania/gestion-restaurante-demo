namespace GestionRestaurante.Entidades;

/// <summary>
/// Agrupación de productos del menú (Entradas, Bebidas, Postres...). Tabla: Categoria.
/// </summary>
public class Categoria
{
    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool EsActivo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public ICollection<Producto> ListaProducto { get; set; } = new List<Producto>();
}
