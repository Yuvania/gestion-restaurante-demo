using GestionRestaurante.Datos;
using GestionRestaurante.DTOs;
using GestionRestaurante.Entidades;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Servicios;

/// <summary>
/// Módulo de categorías: registrar, modificar, consultar, activar y desactivar.
/// </summary>
public class CategoriaServicio : ICategoriaServicio
{
    private readonly ContextoRestaurante _contexto;
    private readonly TimeProvider _proveedorTiempo;

    public CategoriaServicio(ContextoRestaurante contexto, TimeProvider proveedorTiempo)
    {
        _contexto = contexto;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<List<CategoriaRespuesta>> ObtenerCategoriasAsync(string? nombre, bool? esActivo)
    {
        var consulta = _contexto.Categoria.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var patron = UtilidadTexto.CrearPatronContiene(nombre);
            consulta = consulta.Where(categoria => EF.Functions.Like(categoria.Nombre, patron));
        }

        if (esActivo.HasValue)
        {
            consulta = consulta.Where(categoria => categoria.EsActivo == esActivo.Value);
        }

        return await consulta
            .OrderBy(categoria => categoria.Nombre)
            .Select(categoria => new CategoriaRespuesta
            {
                IdCategoria = categoria.IdCategoria,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                EsActivo = categoria.EsActivo,
                FechaCreacion = categoria.FechaCreacion,
                FechaModificacion = categoria.FechaModificacion,
                CantidadProducto = categoria.ListaProducto.Count,
            })
            .ToListAsync();
    }

    public async Task<CategoriaRespuesta> ObtenerCategoriaPorIdAsync(int idCategoria)
    {
        var categoria = await _contexto.Categoria
            .AsNoTracking()
            .Where(registro => registro.IdCategoria == idCategoria)
            .Select(registro => new CategoriaRespuesta
            {
                IdCategoria = registro.IdCategoria,
                Nombre = registro.Nombre,
                Descripcion = registro.Descripcion,
                EsActivo = registro.EsActivo,
                FechaCreacion = registro.FechaCreacion,
                FechaModificacion = registro.FechaModificacion,
                CantidadProducto = registro.ListaProducto.Count,
            })
            .FirstOrDefaultAsync();

        return categoria ?? throw new ExcepcionRecursoNoEncontrado("la categoría", idCategoria);
    }

    public async Task<CategoriaRespuesta> RegistrarCategoriaAsync(CrearCategoriaSolicitud solicitud)
    {
        var nombre = UtilidadTexto.NormalizarObligatorio(solicitud.Nombre);
        await ValidarNombreDisponibleAsync(nombre, idCategoriaActual: null);

        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = UtilidadTexto.NormalizarOpcional(solicitud.Descripcion),
            EsActivo = true,
            FechaCreacion = _proveedorTiempo.GetLocalNow().DateTime,
        };

        _contexto.Categoria.Add(categoria);
        await _contexto.SaveChangesAsync();
        return await ObtenerCategoriaPorIdAsync(categoria.IdCategoria);
    }

    public async Task<CategoriaRespuesta> ActualizarCategoriaAsync(int idCategoria, ActualizarCategoriaSolicitud solicitud)
    {
        var categoria = await ObtenerEntidadAsync(idCategoria);
        var nombre = UtilidadTexto.NormalizarObligatorio(solicitud.Nombre);
        await ValidarNombreDisponibleAsync(nombre, idCategoria);

        categoria.Nombre = nombre;
        categoria.Descripcion = UtilidadTexto.NormalizarOpcional(solicitud.Descripcion);
        categoria.FechaModificacion = _proveedorTiempo.GetLocalNow().DateTime;

        await _contexto.SaveChangesAsync();
        return await ObtenerCategoriaPorIdAsync(idCategoria);
    }

    public async Task<CategoriaRespuesta> CambiarEstadoCategoriaAsync(int idCategoria, bool esActivo)
    {
        var categoria = await ObtenerEntidadAsync(idCategoria);

        if (categoria.EsActivo != esActivo)
        {
            categoria.EsActivo = esActivo;
            categoria.FechaModificacion = _proveedorTiempo.GetLocalNow().DateTime;
            await _contexto.SaveChangesAsync();
        }

        return await ObtenerCategoriaPorIdAsync(idCategoria);
    }

    private async Task<Categoria> ObtenerEntidadAsync(int idCategoria) =>
        await _contexto.Categoria.FirstOrDefaultAsync(categoria => categoria.IdCategoria == idCategoria)
        ?? throw new ExcepcionRecursoNoEncontrado("la categoría", idCategoria);

    private async Task ValidarNombreDisponibleAsync(string nombre, int? idCategoriaActual)
    {
        var nombreMinuscula = nombre.ToLower();
        var existe = await _contexto.Categoria.AnyAsync(categoria =>
            categoria.Nombre.ToLower() == nombreMinuscula
            && (idCategoriaActual == null || categoria.IdCategoria != idCategoriaActual));

        if (existe)
        {
            throw new ExcepcionConflicto($"Ya existe una categoría con el nombre «{nombre}».");
        }
    }
}
