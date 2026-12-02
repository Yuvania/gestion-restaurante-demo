using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.Entidades;

/// <summary>
/// Pedido del restaurante. El cliente y la mesa son opcionales. El total se calcula en el backend
/// sumando los subtotales de sus detalles. Tabla: Pedido.
/// </summary>
public class Pedido
{
    public int IdPedido { get; set; }

    public int? IdCliente { get; set; }

    public int? IdMesa { get; set; }

    public DateTime FechaPedido { get; set; }

    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

    /// <summary>Total en céntimos de colón: suma de los subtotales de los detalles.</summary>
    public int Total { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public Cliente? Cliente { get; set; }

    public Mesa? Mesa { get; set; }

    public ICollection<DetallePedido> ListaDetallePedido { get; set; } = new List<DetallePedido>();
}
