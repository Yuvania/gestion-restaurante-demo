namespace GestionRestaurante.DTOs;

/// <summary>
/// Indicadores del panel principal. Las ventas solo consideran pedidos completados.
/// </summary>
public class ResumenPanelRespuesta
{
    public DateOnly Fecha { get; set; }

    /// <summary>Ingresos del día en céntimos de colón.</summary>
    public long VentaDelDia { get; set; }

    public int CantidadPedidoCompletadoDelDia { get; set; }

    /// <summary>Pedidos Pendiente o EnPreparacion (de cualquier fecha).</summary>
    public int CantidadPedidoActivo { get; set; }

    public int CantidadMesaDisponible { get; set; }

    public int CantidadMesaOcupada { get; set; }

    public int CantidadProductoActivo { get; set; }

    public int CantidadCliente { get; set; }
}
