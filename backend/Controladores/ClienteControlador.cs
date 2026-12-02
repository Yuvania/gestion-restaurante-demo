using GestionRestaurante.DTOs;
using GestionRestaurante.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Controladores;

/// <summary>
/// Módulo de clientes.
/// </summary>
[ApiController]
[Route("api/clientes")]
[Tags("Clientes")]
[Produces("application/json")]
public class ClienteControlador : ControllerBase
{
    private readonly IClienteServicio _clienteServicio;

    public ClienteControlador(IClienteServicio clienteServicio)
    {
        _clienteServicio = clienteServicio;
    }

    /// <summary>Consulta los clientes. El parámetro busqueda filtra por nombre, apellidos o teléfono.</summary>
    [HttpGet]
    [ProducesResponseType<List<ClienteRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ClienteRespuesta>>> ObtenerClientes([FromQuery] string? busqueda, [FromQuery] bool? esActivo) =>
        Ok(await _clienteServicio.ObtenerClientesAsync(busqueda, esActivo));

    /// <summary>Consulta un cliente por su identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ClienteRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteRespuesta>> ObtenerClientePorId(int id) =>
        Ok(await _clienteServicio.ObtenerClientePorIdAsync(id));

    /// <summary>Registra un cliente.</summary>
    [HttpPost]
    [ProducesResponseType<ClienteRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteRespuesta>> RegistrarCliente(CrearClienteSolicitud solicitud)
    {
        var cliente = await _clienteServicio.RegistrarClienteAsync(solicitud);
        return CreatedAtAction(nameof(ObtenerClientePorId), new { id = cliente.IdCliente }, cliente);
    }

    /// <summary>Modifica los datos de un cliente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<ClienteRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteRespuesta>> ActualizarCliente(int id, ActualizarClienteSolicitud solicitud) =>
        Ok(await _clienteServicio.ActualizarClienteAsync(id, solicitud));

    /// <summary>Activa o desactiva un cliente. Un cliente inactivo no se puede asociar a pedidos nuevos.</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType<ClienteRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteRespuesta>> CambiarEstadoCliente(int id, CambiarEstadoActivoSolicitud solicitud) =>
        Ok(await _clienteServicio.CambiarEstadoClienteAsync(id, solicitud.EsActivo!.Value));
}
