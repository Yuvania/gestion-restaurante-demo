using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.Interfaces;

/// <summary>
/// Operaciones del módulo de pedidos. Todas las que modifican datos usan transacción.
/// </summary>
public interface IPedidoServicio
{
    Task<List<PedidoResumenRespuesta>> ObtenerPedidosAsync(FiltroPedidoSolicitud filtro);

    Task<PedidoRespuesta> ObtenerPedidoPorIdAsync(int idPedido);

    Task<PedidoRespuesta> RegistrarPedidoAsync(CrearPedidoSolicitud solicitud);

    Task<PedidoRespuesta> ActualizarPedidoAsync(int idPedido, ActualizarPedidoSolicitud solicitud);

    Task<PedidoRespuesta> AgregarDetalleAsync(int idPedido, AgregarDetallePedidoSolicitud solicitud);

    Task<PedidoRespuesta> ActualizarDetalleAsync(int idPedido, int idDetallePedido, ActualizarDetallePedidoSolicitud solicitud);

    Task<PedidoRespuesta> EliminarDetalleAsync(int idPedido, int idDetallePedido);

    Task<PedidoRespuesta> CambiarEstadoPedidoAsync(int idPedido, EstadoPedido estadoNuevo);
}
