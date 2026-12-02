namespace GestionRestaurante.DTOs;

/// <summary>
/// Categoría devuelta por la API.
/// </summary>
public class CategoriaRespuesta
{
    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool EsActivo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>Cantidad de productos asociados a la categoría.</summary>
    public int CantidadProducto { get; set; }
}
