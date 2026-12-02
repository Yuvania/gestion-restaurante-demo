namespace GestionRestaurante.DTOs;

/// <summary>
/// Cantidad de pedidos de un rango de fechas, total y por estado.
/// </summary>
public class ReporteCantidadPedidoRespuesta
{
    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int CantidadTotal { get; set; }

    public List<CantidadPedidoPorEstadoRespuesta> ListaPorEstado { get; set; } = new();
}
