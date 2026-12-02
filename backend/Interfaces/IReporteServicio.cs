using GestionRestaurante.DTOs;

namespace GestionRestaurante.Interfaces;

/// <summary>
/// Reportes de ventas. Solo consideran pedidos completados.
/// </summary>
public interface IReporteServicio
{
    Task<ReporteVentaRespuesta> ObtenerVentasDelDiaAsync();

    Task<ReporteVentaRespuesta> ObtenerVentasPorRangoAsync(DateOnly fechaInicio, DateOnly fechaFin);

    Task<List<ProductoMasVendidoRespuesta>> ObtenerProductosMasVendidosAsync(DateOnly? fechaInicio, DateOnly? fechaFin, int cantidad);

    Task<ReporteCantidadPedidoRespuesta> ObtenerCantidadPedidosAsync(DateOnly fechaInicio, DateOnly fechaFin);

    Task<ResumenPanelRespuesta> ObtenerResumenPanelAsync();
}
