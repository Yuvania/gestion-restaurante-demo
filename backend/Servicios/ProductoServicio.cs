using GestionRestaurante.Datos;
using GestionRestaurante.DTOs;
using GestionRestaurante.Entidades;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Interfaces;
using GestionRestaurante.Validaciones;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Servicios;

/// <summary>
/// Módulo de productos: registrar, modificar, consultar, asociar a categorías,
/// actualizar precios, activar, desactivar y buscar por nombre.
/// </summary>
public class ProductoServicio : IProductoServicio
{
    private readonly ContextoRestaurante _contexto;
    private readonly TimeProvider _proveedorTiempo;

    public ProductoServicio(ContextoRestaurante contexto, TimeProvider proveedorTiempo)
    {
        _contexto = contexto;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<List<ProductoRespuesta>> ObtenerProductosAsync(string? nombre, int? idCategoria, bool? esActivo)
    {
        var consulta = _contexto.Producto.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var patron = UtilidadTexto.CrearPatronContiene(nombre);
            consulta = consulta.Where(producto => EF.Functions.Like(producto.Nombre, patron));
        }

        if (idCategoria.HasValue)
        {
            consulta = consulta.Where(producto => producto.IdCategoria == idCategoria.Value);
        }

        if (esActivo.HasValue)
        {
            consulta = consulta.Where(producto => producto.EsActivo == esActivo.Value);
        }

        return await ProyectarRespuesta(consulta
                .OrderBy(producto => producto.Categoria.Nombre)
                .ThenBy(producto => producto.Nombre))
            .ToListAsync();
    }

    public async Task<ProductoRespuesta> ObtenerProductoPorIdAsync(int idProducto)
    {
        var producto = await ProyectarRespuesta(_contexto.Producto
                .AsNoTracking()
                .Where(registro => registro.IdProducto == idProducto))
            .FirstOrDefaultAsync();

        return producto ?? throw new ExcepcionRecursoNoEncontrado("el producto", idProducto);
    }

    public async Task<ProductoRespuesta> RegistrarProductoAsync(CrearProductoSolicitud solicitud)
    {
        ValidarPrecio(solicitud.Precio);
        var categoria = await ObtenerCategoriaAsync(solicitud.IdCategoria);
        if (!categoria.EsActivo)
        {
            throw new ExcepcionNegocio($"No se puede registrar un producto en la categoría inactiva «{categoria.Nombre}».");
        }

        var nombre = UtilidadTexto.NormalizarObligatorio(solicitud.Nombre);
        await ValidarNombreDisponibleAsync(nombre, idProductoActual: null);

        var producto = new Producto
        {
            IdCategoria = categoria.IdCategoria,
            Nombre = nombre,
            Descripcion = UtilidadTexto.NormalizarOpcional(solicitud.Descripcion),
            Precio = solicitud.Precio,
            EsActivo = true,
            FechaCreacion = _proveedorTiempo.GetLocalNow().DateTime,
        };

        _contexto.Producto.Add(producto);
        await _contexto.SaveChangesAsync();
        return await ObtenerProductoPorIdAsync(producto.IdProducto);
    }

    public async Task<ProductoRespuesta> ActualizarProductoAsync(int idProducto, ActualizarProductoSolicitud solicitud)
    {
        ValidarPrecio(solicitud.Precio);
        var producto = await ObtenerEntidadAsync(idProducto);

        if (producto.IdCategoria != solicitud.IdCategoria)
        {
            var categoriaNueva = await ObtenerCategoriaAsync(solicitud.IdCategoria);
            if (!categoriaNueva.EsActivo)
            {
                throw new ExcepcionNegocio($"No se puede asociar el producto a la categoría inactiva «{categoriaNueva.Nombre}».");
            }

            producto.IdCategoria = categoriaNueva.IdCategoria;
        }

        var nombre = UtilidadTexto.NormalizarObligatorio(solicitud.Nombre);
        await ValidarNombreDisponibleAsync(nombre, idProducto);

        producto.Nombre = nombre;
        producto.Descripcion = UtilidadTexto.NormalizarOpcional(solicitud.Descripcion);
        producto.Precio = solicitud.Precio;
        producto.FechaModificacion = _proveedorTiempo.GetLocalNow().DateTime;

        await _contexto.SaveChangesAsync();
        return await ObtenerProductoPorIdAsync(idProducto);
    }

    public async Task<ProductoRespuesta> ActualizarPrecioAsync(int idProducto, int precio)
    {
        ValidarPrecio(precio);
        var producto = await ObtenerEntidadAsync(idProducto);

        // Los detalles de pedidos existentes conservan su PrecioUnitario: no se tocan aquí.
        producto.Precio = precio;
        producto.FechaModificacion = _proveedorTiempo.GetLocalNow().DateTime;

        await _contexto.SaveChangesAsync();
        return await ObtenerProductoPorIdAsync(idProducto);
    }

    public async Task<ProductoRespuesta> CambiarEstadoProductoAsync(int idProducto, bool esActivo)
    {
        var producto = await ObtenerEntidadAsync(idProducto);

        if (producto.EsActivo != esActivo)
        {
            producto.EsActivo = esActivo;
            producto.FechaModificacion = _proveedorTiempo.GetLocalNow().DateTime;
            await _contexto.SaveChangesAsync();
        }

        return await ObtenerProductoPorIdAsync(idProducto);
    }

    private static IQueryable<ProductoRespuesta> ProyectarRespuesta(IQueryable<Producto> consulta) =>
        consulta.Select(producto => new ProductoRespuesta
        {
            IdProducto = producto.IdProducto,
            IdCategoria = producto.IdCategoria,
            NombreCategoria = producto.Categoria.Nombre,
            CategoriaEsActiva = producto.Categoria.EsActivo,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            Precio = producto.Precio,
            EsActivo = producto.EsActivo,
            DisponibleParaPedido = producto.EsActivo && producto.Categoria.EsActivo,
            FechaCreacion = producto.FechaCreacion,
            FechaModificacion = producto.FechaModificacion,
        });

    private static void ValidarPrecio(int precio)
    {
        if (precio < ReglaNegocio.PrecioMinimo)
        {
            throw new ExcepcionNegocio("El precio del producto debe ser mayor que cero.");
        }
    }

    private async Task<Producto> ObtenerEntidadAsync(int idProducto) =>
        await _contexto.Producto.FirstOrDefaultAsync(producto => producto.IdProducto == idProducto)
        ?? throw new ExcepcionRecursoNoEncontrado("el producto", idProducto);

    private async Task<Categoria> ObtenerCategoriaAsync(int idCategoria) =>
        await _contexto.Categoria.FirstOrDefaultAsync(categoria => categoria.IdCategoria == idCategoria)
        ?? throw new ExcepcionNegocio($"La categoría con identificador {idCategoria} no existe.");

    private async Task ValidarNombreDisponibleAsync(string nombre, int? idProductoActual)
    {
        var nombreMinuscula = nombre.ToLower();
        var existe = await _contexto.Producto.AnyAsync(producto =>
            producto.Nombre.ToLower() == nombreMinuscula
            && (idProductoActual == null || producto.IdProducto != idProductoActual));

        if (existe)
        {
            throw new ExcepcionConflicto($"Ya existe un producto con el nombre «{nombre}».");
        }
    }
}
