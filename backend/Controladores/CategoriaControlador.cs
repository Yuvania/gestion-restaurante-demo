using GestionRestaurante.DTOs;
using GestionRestaurante.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Controladores;

/// <summary>
/// Módulo de categorías.
/// </summary>
[ApiController]
[Route("api/categorias")]
[Tags("Categorías")]
[Produces("application/json")]
public class CategoriaControlador : ControllerBase
{
    private readonly ICategoriaServicio _categoriaServicio;

    public CategoriaControlador(ICategoriaServicio categoriaServicio)
    {
        _categoriaServicio = categoriaServicio;
    }

    /// <summary>Consulta las categorías, con filtro opcional por nombre y estado.</summary>
    [HttpGet]
    [ProducesResponseType<List<CategoriaRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoriaRespuesta>>> ObtenerCategorias([FromQuery] string? nombre, [FromQuery] bool? esActivo) =>
        Ok(await _categoriaServicio.ObtenerCategoriasAsync(nombre, esActivo));

    /// <summary>Consulta una categoría por su identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<CategoriaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaRespuesta>> ObtenerCategoriaPorId(int id) =>
        Ok(await _categoriaServicio.ObtenerCategoriaPorIdAsync(id));

    /// <summary>Registra una categoría. Queda activa.</summary>
    [HttpPost]
    [ProducesResponseType<CategoriaRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaRespuesta>> RegistrarCategoria(CrearCategoriaSolicitud solicitud)
    {
        var categoria = await _categoriaServicio.RegistrarCategoriaAsync(solicitud);
        return CreatedAtAction(nameof(ObtenerCategoriaPorId), new { id = categoria.IdCategoria }, categoria);
    }

    /// <summary>Modifica el nombre y la descripción de una categoría.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<CategoriaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaRespuesta>> ActualizarCategoria(int id, ActualizarCategoriaSolicitud solicitud) =>
        Ok(await _categoriaServicio.ActualizarCategoriaAsync(id, solicitud));

    /// <summary>Activa o desactiva una categoría. Los productos de una categoría inactiva no se pueden agregar a pedidos.</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType<CategoriaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaRespuesta>> CambiarEstadoCategoria(int id, CambiarEstadoActivoSolicitud solicitud) =>
        Ok(await _categoriaServicio.CambiarEstadoCategoriaAsync(id, solicitud.EsActivo!.Value));
}
