namespace GestionRestaurante.Enumeraciones;

/// <summary>
/// Estados posibles de un pedido. Se guardan como texto en la columna Pedido.Estado.
/// </summary>
public enum EstadoPedido
{
    /// <summary>Pedido registrado que aún no entra a cocina. Se pueden agregar, modificar y eliminar productos.</summary>
    Pendiente,

    /// <summary>Pedido en cocina. Se pueden agregar productos y modificar cantidades, pero no eliminar productos.</summary>
    EnPreparacion,

    /// <summary>Pedido entregado y cobrado. Es el único estado que cuenta en los reportes de ventas.</summary>
    Completado,

    /// <summary>Pedido anulado. No cuenta en las ventas y no se puede modificar.</summary>
    Cancelado
}
