using GestionRestaurante.DTOs;
using GestionRestaurante.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Controladores;

/// <summary>
/// Módulo de pedidos. Los importes se calculan en el backend y se devuelven en céntimos de colón.
/// </summary>
[ApiController]
[Route("api/pedidos")]
[Tags("Pedidos")]
[Produces("application/json")]
public class PedidoControlador : ControllerBase
{
    private readonly IPedidoServicio _pedidoServicio;

    public PedidoControlador(IPedidoServicio pedidoServicio)
    {
        _pedidoServicio = pedidoServicio;
    }

    /// <summary>Historial de pedidos, del más reciente al más antiguo, con filtros opcionales.</summary>
    [HttpGet]
    [ProducesResponseType<List<PedidoResumenRespuesta>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PedidoResumenRespuesta>>> ObtenerPedidos([FromQuery] FiltroPedidoSolicitud filtro) =>
        Ok(await _pedidoServicio.ObtenerPedidosAsync(filtro));

    /// <summary>Consulta un pedido con sus productos.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PedidoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoRespuesta>> ObtenerPedidoPorId(int id) =>
        Ok(await _pedidoServicio.ObtenerPedidoPorIdAsync(id));

    /// <summary>Registra un pedido con uno o más productos. Cliente y mesa son opcionales.</summary>
    [HttpPost]
    [ProducesResponseType<PedidoRespuesta>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PedidoRespuesta>> RegistrarPedido(CrearPedidoSolicitud solicitud)
    {
        var pedido = await _pedidoServicio.RegistrarPedidoAsync(solicitud);
        return CreatedAtAction(nameof(ObtenerPedidoPorId), new { id = pedido.IdPedido }, pedido);
    }

    /// <summary>Modifica el cliente y las observaciones de un pedido activo.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<PedidoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoRespuesta>> ActualizarPedido(int id, ActualizarPedidoSolicitud solicitud) =>
        Ok(await _pedidoServicio.ActualizarPedidoAsync(id, solicitud));

    /// <summary>Agrega un producto a un pedido activo.</summary>
    [HttpPost("{id:int}/detalles")]
    [ProducesResponseType<PedidoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoRespuesta>> AgregarDetalle(int id, AgregarDetallePedidoSolicitud solicitud) =>
        Ok(await _pedidoServicio.AgregarDetalleAsync(id, solicitud));

    /// <summary>Modifica la cantidad de un producto de un pedido activo.</summary>
    [HttpPut("{id:int}/detalles/{idDetalle:int}")]
    [ProducesResponseType<PedidoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoRespuesta>> ActualizarDetalle(int id, int idDetalle, ActualizarDetallePedidoSolicitud solicitud) =>
        Ok(await _pedidoServicio.ActualizarDetalleAsync(id, idDetalle, solicitud));

    /// <summary>Elimina un producto de un pedido Pendiente.</summary>
    [HttpDelete("{id:int}/detalles/{idDetalle:int}")]
    [ProducesResponseType<PedidoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoRespuesta>> EliminarDetalle(int id, int idDetalle) =>
        Ok(await _pedidoServicio.EliminarDetalleAsync(id, idDetalle));

    /// <summary>Cambia el estado del pedido (EnPreparacion, Completado o Cancelado). Completar o cancelar libera la mesa.</summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType<PedidoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoRespuesta>> CambiarEstadoPedido(int id, CambiarEstadoPedidoSolicitud solicitud) =>
        Ok(await _pedidoServicio.CambiarEstadoPedidoAsync(id, solicitud.Estado!.Value));
}
