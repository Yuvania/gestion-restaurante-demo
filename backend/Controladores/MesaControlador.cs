using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Controladores;

/// <summary>
/// Módulo de mesas.
/// </summary>
[ApiController]
[Route("api/mesas")]
[Tags("Mesas")]
[Produces("application/json")]
public class MesaControlador : ControllerBase
{
    private readonly IMesaServicio _mesaServicio;

    public MesaControlador(IMesaServicio mesaServicio)
    {
        _mesaServicio = mesaServicio;
    }

    /// <summary>Consulta las mesas, con filtro opcional por estado.</summary>
    [HttpGet]
    [ProducesResponseType<List<MesaRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MesaRespuesta>>> ObtenerMesas([FromQuery] EstadoMesa? estado) =>
        Ok(await _mesaServicio.ObtenerMesasAsync(estado));

    /// <summary>Consulta la disponibilidad: mesas Disponibles con al menos la capacidad indicada.</summary>
    [HttpGet("disponibles")]
    [ProducesResponseType<List<MesaRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MesaRespuesta>>> ObtenerMesasDisponibles([FromQuery] int? capacidadMinima) =>
        Ok(await _mesaServicio.ObtenerMesasDisponiblesAsync(capacidadMinima));

    /// <summary>Consulta una mesa por su identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<MesaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MesaRespuesta>> ObtenerMesaPorId(int id) =>
        Ok(await _mesaServicio.ObtenerMesaPorIdAsync(id));

    /// <summary>Registra una mesa. El número de mesa debe ser único.</summary>
    [HttpPost]
    [ProducesResponseType<MesaRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MesaRespuesta>> RegistrarMesa(CrearMesaSolicitud solicitud)
    {
        var mesa = await _mesaServicio.RegistrarMesaAsync(solicitud);
        return CreatedAtAction(nameof(ObtenerMesaPorId), new { id = mesa.IdMesa }, mesa);
    }

    /// <summary>Modifica el número y la capacidad de una mesa.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<MesaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MesaRespuesta>> ActualizarMesa(int id, ActualizarMesaSolicitud solicitud) =>
        Ok(await _mesaServicio.ActualizarMesaAsync(id, solicitud));

    /// <summary>Cambia el estado de una mesa (Disponible, Ocupada o Inactiva).</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType<MesaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MesaRespuesta>> CambiarEstadoMesa(int id, CambiarEstadoMesaSolicitud solicitud) =>
        Ok(await _mesaServicio.CambiarEstadoMesaAsync(id, solicitud.Estado!.Value));
}
