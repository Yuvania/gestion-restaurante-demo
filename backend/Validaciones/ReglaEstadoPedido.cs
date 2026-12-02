using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.Validaciones;

/// <summary>
/// Reglas sobre los estados de un pedido: qué transiciones se permiten y qué
/// operaciones admite cada estado.
/// </summary>
public static class ReglaEstadoPedido
{
    private static readonly Dictionary<EstadoPedido, EstadoPedido[]> TransicionPermitida = new()
    {
        [EstadoPedido.Pendiente] = new[] { EstadoPedido.EnPreparacion, EstadoPedido.Completado, EstadoPedido.Cancelado },
        [EstadoPedido.EnPreparacion] = new[] { EstadoPedido.Completado, EstadoPedido.Cancelado },
        [EstadoPedido.Completado] = Array.Empty<EstadoPedido>(),
        [EstadoPedido.Cancelado] = Array.Empty<EstadoPedido>(),
    };

    /// <summary>Un pedido activo ocupa su mesa: Pendiente o EnPreparacion.</summary>
    public static bool EsActivo(EstadoPedido estado) =>
        estado is EstadoPedido.Pendiente or EstadoPedido.EnPreparacion;

    /// <summary>Los pedidos completados o cancelados no se pueden modificar.</summary>
    public static bool PermiteModificar(EstadoPedido estado) => EsActivo(estado);

    /// <summary>Solo se pueden eliminar productos de pedidos pendientes.</summary>
    public static bool PermiteEliminarDetalle(EstadoPedido estado) =>
        estado == EstadoPedido.Pendiente;

    /// <summary>Indica si un pedido puede pasar del estado actual al estado nuevo.</summary>
    public static bool EsTransicionValida(EstadoPedido estadoActual, EstadoPedido estadoNuevo) =>
        TransicionPermitida[estadoActual].Contains(estadoNuevo);

    /// <summary>Estados a los que puede pasar un pedido desde su estado actual.</summary>
    public static IReadOnlyList<EstadoPedido> ObtenerEstadoSiguiente(EstadoPedido estadoActual) =>
        TransicionPermitida[estadoActual];

    /// <summary>Al completar o cancelar un pedido, su mesa debe quedar disponible.</summary>
    public static bool LiberaMesa(EstadoPedido estadoNuevo) =>
        estadoNuevo is EstadoPedido.Completado or EstadoPedido.Cancelado;
}
