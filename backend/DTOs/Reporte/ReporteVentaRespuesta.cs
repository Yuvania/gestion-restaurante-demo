namespace GestionRestaurante.DTOs;

/// <summary>
/// Reporte de ventas de un rango de fechas. Solo considera pedidos completados.
/// Importes en céntimos de colón.
/// </summary>
public class ReporteVentaRespuesta
{
    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    /// <summary>Cantidad de pedidos completados en el rango.</summary>
    public int CantidadPedido { get; set; }

    /// <summary>Suma de los totales de los pedidos completados.</summary>
    public long IngresoTotal { get; set; }

    /// <summary>Ingreso total entre cantidad de pedidos, redondeado al céntimo.</summary>
    public long TicketPromedio { get; set; }

    /// <summary>Cantidad de productos vendidos (suma de cantidades).</summary>
    public int CantidadProductoVendido { get; set; }

    public List<VentaDiariaRespuesta> ListaVentaDiaria { get; set; } = new();
}
