namespace GestionRestaurante.Enumeraciones;

/// <summary>
/// Estados posibles de una mesa. Se guardan como texto en la columna Mesa.Estado.
/// </summary>
public enum EstadoMesa
{
    /// <summary>La mesa puede recibir un pedido nuevo.</summary>
    Disponible,

    /// <summary>La mesa tiene un pedido activo (Pendiente o EnPreparacion) o fue marcada como ocupada.</summary>
    Ocupada,

    /// <summary>La mesa está fuera de servicio y no puede recibir pedidos.</summary>
    Inactiva
}
