using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Pedido completo con sus líneas y los estados a los que puede pasar.
/// </summary>
public class PedidoRespuesta : PedidoResumenRespuesta
{
    public List<DetallePedidoRespuesta> ListaDetalle { get; set; } = new();

    /// <summary>Estados válidos a los que puede pasar el pedido desde su estado actual.</summary>
    public List<EstadoPedido> ListaEstadoSiguiente { get; set; } = new();

    /// <summary>Indica si todavía se pueden agregar productos o cambiar cantidades.</summary>
    public bool PermiteModificar { get; set; }

    /// <summary>Indica si se pueden eliminar productos (solo pedidos Pendiente).</summary>
    public bool PermiteEliminarDetalle { get; set; }
}
