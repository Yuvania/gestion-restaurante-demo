using GestionRestaurante.Datos;
using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Interfaces;
using GestionRestaurante.Validaciones;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Servicios;

/// <summary>
/// Módulo de reportes. Las ventas e ingresos solo consideran pedidos Completado y se
/// agrupan por la fecha del pedido (FechaPedido). Importes en céntimos de colón.
/// </summary>
public class ReporteServicio : IReporteServicio
{
    private readonly ContextoRestaurante _contexto;
    private readonly TimeProvider _proveedorTiempo;

    public ReporteServicio(ContextoRestaurante contexto, TimeProvider proveedorTiempo)
    {
        _contexto = contexto;
        _proveedorTiempo = proveedorTiempo;
    }

    public Task<ReporteVentaRespuesta> ObtenerVentasDelDiaAsync()
    {
        var hoy = ObtenerHoy();
        return ObtenerVentasPorRangoAsync(hoy, hoy);
    }

    public async Task<ReporteVentaRespuesta> ObtenerVentasPorRangoAsync(DateOnly fechaInicio, DateOnly fechaFin)
    {
        var (desde, hasta) = ValidadorFechaReporte.ObtenerIntervalo(fechaInicio, fechaFin);

        var listaPedido = await _contexto.Pedido
            .AsNoTracking()
            .Where(pedido => pedido.Estado == EstadoPedido.Completado
                && pedido.FechaPedido >= desde
                && pedido.FechaPedido < hasta)
            .Select(pedido => new { pedido.FechaPedido, pedido.Total })
            .ToListAsync();

        var cantidadProductoVendido = await _contexto.DetallePedido
            .AsNoTracking()
            .Where(detalle => detalle.Pedido.Estado == EstadoPedido.Completado
                && detalle.Pedido.FechaPedido >= desde
                && detalle.Pedido.FechaPedido < hasta)
            .SumAsync(detalle => detalle.Cantidad);

        var diccionarioDia = listaPedido
            .GroupBy(pedido => DateOnly.FromDateTime(pedido.FechaPedido))
            .ToDictionary(
                grupo => grupo.Key,
                grupo => new VentaDiariaRespuesta
                {
                    Fecha = grupo.Key,
                    CantidadPedido = grupo.Count(),
                    IngresoTotal = grupo.Sum(pedido => (long)pedido.Total),
                });

        // Se devuelven todos los días del rango, también los que no tuvieron ventas.
        var listaVentaDiaria = new List<VentaDiariaRespuesta>();
        for (var fecha = fechaInicio; fecha <= fechaFin; fecha = fecha.AddDays(1))
        {
            listaVentaDiaria.Add(diccionarioDia.TryGetValue(fecha, out var ventaDiaria)
                ? ventaDiaria
                : new VentaDiariaRespuesta { Fecha = fecha });
        }

        var ingresoTotal = listaPedido.Sum(pedido => (long)pedido.Total);
        var cantidadPedido = listaPedido.Count;

        return new ReporteVentaRespuesta
        {
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            CantidadPedido = cantidadPedido,
            IngresoTotal = ingresoTotal,
            TicketPromedio = cantidadPedido == 0 ? 0 : (long)Math.Round((decimal)ingresoTotal / cantidadPedido, MidpointRounding.AwayFromZero),
            CantidadProductoVendido = cantidadProductoVendido,
            ListaVentaDiaria = listaVentaDiaria,
        };
    }

    public async Task<List<ProductoMasVendidoRespuesta>> ObtenerProductosMasVendidosAsync(DateOnly? fechaInicio, DateOnly? fechaFin, int cantidad)
    {
        if (cantidad < 1 || cantidad > 100)
        {
            throw new ExcepcionNegocio("La cantidad de productos del reporte debe estar entre 1 y 100.");
        }

        if (fechaInicio.HasValue != fechaFin.HasValue)
        {
            throw new ExcepcionNegocio("Debe indicar ambas fechas (inicial y final) o ninguna.");
        }

        var consulta = _contexto.DetallePedido
            .AsNoTracking()
            .Where(detalle => detalle.Pedido.Estado == EstadoPedido.Completado);

        if (fechaInicio.HasValue && fechaFin.HasValue)
        {
            var (desde, hasta) = ValidadorFechaReporte.ObtenerIntervalo(fechaInicio.Value, fechaFin.Value);
            consulta = consulta.Where(detalle => detalle.Pedido.FechaPedido >= desde && detalle.Pedido.FechaPedido < hasta);
        }

        var listaAgrupada = await consulta
            .GroupBy(detalle => new
            {
                detalle.IdProducto,
                NombreProducto = detalle.Producto.Nombre,
                NombreCategoria = detalle.Producto.Categoria.Nombre,
            })
            .Select(grupo => new
            {
                grupo.Key.IdProducto,
                grupo.Key.NombreProducto,
                grupo.Key.NombreCategoria,
                CantidadVendida = grupo.Sum(detalle => detalle.Cantidad),
                IngresoTotal = grupo.Sum(detalle => (long)detalle.Subtotal),
            })
            .OrderByDescending(registro => registro.CantidadVendida)
            .ThenByDescending(registro => registro.IngresoTotal)
            .Take(cantidad)
            .ToListAsync();

        return listaAgrupada
            .Select(registro => new ProductoMasVendidoRespuesta
            {
                IdProducto = registro.IdProducto,
                NombreProducto = registro.NombreProducto,
                NombreCategoria = registro.NombreCategoria,
                CantidadVendida = registro.CantidadVendida,
                IngresoTotal = registro.IngresoTotal,
            })
            .ToList();
    }

    public async Task<ReporteCantidadPedidoRespuesta> ObtenerCantidadPedidosAsync(DateOnly fechaInicio, DateOnly fechaFin)
    {
        var (desde, hasta) = ValidadorFechaReporte.ObtenerIntervalo(fechaInicio, fechaFin);

        var listaConteo = await _contexto.Pedido
            .AsNoTracking()
            .Where(pedido => pedido.FechaPedido >= desde && pedido.FechaPedido < hasta)
            .GroupBy(pedido => pedido.Estado)
            .Select(grupo => new { Estado = grupo.Key, CantidadPedido = grupo.Count() })
            .ToListAsync();

        var listaPorEstado = Enum.GetValues<EstadoPedido>()
            .Select(estado => new CantidadPedidoPorEstadoRespuesta
            {
                Estado = estado,
                CantidadPedido = listaConteo.FirstOrDefault(conteo => conteo.Estado == estado)?.CantidadPedido ?? 0,
            })
            .ToList();

        return new ReporteCantidadPedidoRespuesta
        {
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            CantidadTotal = listaPorEstado.Sum(registro => registro.CantidadPedido),
            ListaPorEstado = listaPorEstado,
        };
    }

    public async Task<ResumenPanelRespuesta> ObtenerResumenPanelAsync()
    {
        var hoy = ObtenerHoy();
        var (desde, hasta) = ValidadorFechaReporte.ObtenerIntervalo(hoy, hoy);

        var consultaCompletadoHoy = _contexto.Pedido
            .AsNoTracking()
            .Where(pedido => pedido.Estado == EstadoPedido.Completado
                && pedido.FechaPedido >= desde
                && pedido.FechaPedido < hasta);

        return new ResumenPanelRespuesta
        {
            Fecha = hoy,
            VentaDelDia = await consultaCompletadoHoy.SumAsync(pedido => (long)pedido.Total),
            CantidadPedidoCompletadoDelDia = await consultaCompletadoHoy.CountAsync(),
            CantidadPedidoActivo = await _contexto.Pedido.CountAsync(pedido =>
                pedido.Estado == EstadoPedido.Pendiente || pedido.Estado == EstadoPedido.EnPreparacion),
            CantidadMesaDisponible = await _contexto.Mesa.CountAsync(mesa => mesa.EsActivo && mesa.Estado == EstadoMesa.Disponible),
            CantidadMesaOcupada = await _contexto.Mesa.CountAsync(mesa => mesa.Estado == EstadoMesa.Ocupada),
            CantidadProductoActivo = await _contexto.Producto.CountAsync(producto => producto.EsActivo),
            CantidadCliente = await _contexto.Cliente.CountAsync(cliente => cliente.EsActivo),
        };
    }

    private DateOnly ObtenerHoy() => DateOnly.FromDateTime(_proveedorTiempo.GetLocalNow().DateTime);
}
