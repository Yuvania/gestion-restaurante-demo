using GestionRestaurante.DTOs;
using GestionRestaurante.Interfaces;
using GestionRestaurante.Validaciones;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Controladores;

/// <summary>
/// Módulo de reportes. Las ventas solo consideran pedidos Completado. Importes en céntimos de colón.
/// </summary>
[ApiController]
[Route("api/reportes")]
[Tags("Reportes")]
[Produces("application/json")]
public class ReporteControlador : ControllerBase
{
    private readonly IReporteServicio _reporteServicio;
    private readonly TimeProvider _proveedorTiempo;

    public ReporteControlador(IReporteServicio reporteServicio, TimeProvider proveedorTiempo)
    {
        _reporteServicio = reporteServicio;
        _proveedorTiempo = proveedorTiempo;
    }

    /// <summary>Ventas de un rango de fechas (aaaa-mm-dd). Sin fechas, devuelve las ventas del día.</summary>
    [HttpGet("ventas")]
    [ProducesResponseType<ReporteVentaRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReporteVentaRespuesta>> ObtenerVentas([FromQuery] DateOnly? fechaInicio, [FromQuery] DateOnly? fechaFin)
    {
        if (fechaInicio is null && fechaFin is null)
        {
            return Ok(await _reporteServicio.ObtenerVentasDelDiaAsync());
        }

        var inicio = fechaInicio ?? fechaFin!.Value;
        var fin = fechaFin ?? fechaInicio!.Value;
        return Ok(await _reporteServicio.ObtenerVentasPorRangoAsync(inicio, fin));
    }

    /// <summary>Ventas del día actual.</summary>
    [HttpGet("ventas-del-dia")]
    [ProducesResponseType<ReporteVentaRespuesta>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ReporteVentaRespuesta>> ObtenerVentasDelDia() =>
        Ok(await _reporteServicio.ObtenerVentasDelDiaAsync());

    /// <summary>Productos más vendidos. Las fechas son opcionales; sin fechas considera todo el historial.</summary>
    [HttpGet("productos-mas-vendidos")]
    [ProducesResponseType<List<ProductoMasVendidoRespuesta>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<ProductoMasVendidoRespuesta>>> ObtenerProductosMasVendidos(
        [FromQuery] DateOnly? fechaInicio,
        [FromQuery] DateOnly? fechaFin,
        [FromQuery] int cantidad = ReglaNegocio.CantidadProductoMasVendidoPorDefecto) =>
        Ok(await _reporteServicio.ObtenerProductosMasVendidosAsync(fechaInicio, fechaFin, cantidad));

    /// <summary>Cantidad de pedidos de un rango de fechas, total y por estado. Sin fechas, usa el día actual.</summary>
    [HttpGet("cantidad-pedidos")]
    [ProducesResponseType<ReporteCantidadPedidoRespuesta>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReporteCantidadPedidoRespuesta>> ObtenerCantidadPedidos([FromQuery] DateOnly? fechaInicio, [FromQuery] DateOnly? fechaFin)
    {
        var hoy = DateOnly.FromDateTime(_proveedorTiempo.GetLocalNow().DateTime);
        var inicio = fechaInicio ?? fechaFin ?? hoy;
        var fin = fechaFin ?? fechaInicio ?? hoy;
        return Ok(await _reporteServicio.ObtenerCantidadPedidosAsync(inicio, fin));
    }

    /// <summary>Indicadores del panel principal.</summary>
    [HttpGet("resumen")]
    [ProducesResponseType<ResumenPanelRespuesta>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumenPanelRespuesta>> ObtenerResumen() =>
        Ok(await _reporteServicio.ObtenerResumenPanelAsync());
}
