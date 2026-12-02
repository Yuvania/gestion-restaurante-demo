using GestionRestaurante.DTOs;
using GestionRestaurante.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Controladores;

/// <summary>
/// Módulo de productos. Los precios se envían y se devuelven en céntimos de colón.
/// </summary>
[ApiController]
[Route("api/productos")]
[Tags("Productos")]
[Produces("application/json")]
public class ProductoControlador : ControllerBase
{
    private readonly IProductoServicio _productoServicio;

    public ProductoControlador(IProductoServicio productoServicio)
    {
        _productoServicio = productoServicio;
    }

    /// <summary>Consulta los productos. Permite buscar por nombre y filtrar por categoría y estado.</summary>
    [HttpGet]
    [ProducesResponseType<List<ProductoRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProductoRespuesta>>> ObtenerProductos(
        [FromQuery] string? nombre,
        [FromQuery] int? idCategoria,
        [FromQuery] bool? esActivo) =>
        Ok(await _productoServicio.ObtenerProductosAsync(nombre, idCategoria, esActivo));

    /// <summary>Consulta un producto por su identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProductoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoRespuesta>> ObtenerProductoPorId(int id) =>
        Ok(await _productoServicio.ObtenerProductoPorIdAsync(id));

    /// <summary>Registra un producto asociado a una categoría activa.</summary>
    [HttpPost]
    [ProducesResponseType<ProductoRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductoRespuesta>> RegistrarProducto(CrearProductoSolicitud solicitud)
    {
        var producto = await _productoServicio.RegistrarProductoAsync(solicitud);
        return CreatedAtAction(nameof(ObtenerProductoPorId), new { id = producto.IdProducto }, producto);
    }

    /// <summary>Modifica un producto (nombre, descripción, categoría y precio).</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<ProductoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductoRespuesta>> ActualizarProducto(int id, ActualizarProductoSolicitud solicitud) =>
        Ok(await _productoServicio.ActualizarProductoAsync(id, solicitud));

    /// <summary>Actualiza solo el precio. Los pedidos existentes conservan el precio con que se registraron.</summary>
    [HttpPatch("{id:int}/precio")]
    [ProducesResponseType<ProductoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoRespuesta>> ActualizarPrecio(int id, ActualizarPrecioSolicitud solicitud) =>
        Ok(await _productoServicio.ActualizarPrecioAsync(id, solicitud.Precio));

    /// <summary>Activa o desactiva un producto. Un producto inactivo no se puede agregar a pedidos nuevos.</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType<ProductoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoRespuesta>> CambiarEstadoProducto(int id, CambiarEstadoActivoSolicitud solicitud) =>
        Ok(await _productoServicio.CambiarEstadoProductoAsync(id, solicitud.EsActivo!.Value));
}
