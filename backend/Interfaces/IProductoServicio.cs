using GestionRestaurante.DTOs;

namespace GestionRestaurante.Interfaces;

/// <summary>
/// Operaciones del módulo de productos.
/// </summary>
public interface IProductoServicio
{
    Task<List<ProductoRespuesta>> ObtenerProductosAsync(string? nombre, int? idCategoria, bool? esActivo);

    Task<ProductoRespuesta> ObtenerProductoPorIdAsync(int idProducto);

    Task<ProductoRespuesta> RegistrarProductoAsync(CrearProductoSolicitud solicitud);

    Task<ProductoRespuesta> ActualizarProductoAsync(int idProducto, ActualizarProductoSolicitud solicitud);

    Task<ProductoRespuesta> ActualizarPrecioAsync(int idProducto, int precio);

    Task<ProductoRespuesta> CambiarEstadoProductoAsync(int idProducto, bool esActivo);
}
