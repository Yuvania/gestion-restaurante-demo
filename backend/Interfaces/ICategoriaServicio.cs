using GestionRestaurante.DTOs;

namespace GestionRestaurante.Interfaces;

/// <summary>
/// Operaciones del módulo de categorías.
/// </summary>
public interface ICategoriaServicio
{
    Task<List<CategoriaRespuesta>> ObtenerCategoriasAsync(string? nombre, bool? esActivo);

    Task<CategoriaRespuesta> ObtenerCategoriaPorIdAsync(int idCategoria);

    Task<CategoriaRespuesta> RegistrarCategoriaAsync(CrearCategoriaSolicitud solicitud);

    Task<CategoriaRespuesta> ActualizarCategoriaAsync(int idCategoria, ActualizarCategoriaSolicitud solicitud);

    Task<CategoriaRespuesta> CambiarEstadoCategoriaAsync(int idCategoria, bool esActivo);
}
