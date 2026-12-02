using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Pruebas.Utilidades;
using GestionRestaurante.Servicios;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Pruebas.Unitarias;

public class ReporteServicioPruebas : IDisposable
{
    private readonly BaseDatosEnMemoria _baseDatos = new();

    public void Dispose() => _baseDatos.Dispose();

    private static DateOnly Hoy => DateOnly.FromDateTime(ProveedorTiempoFijo.FechaPorDefecto);

    [Fact]
    public async Task ObtenerVentasPorRango_SoloConsideraPedidosCompletados()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new ReporteServicio(contexto, _baseDatos.ProveedorTiempo);
        var fechaInicio = Hoy.AddDays(-10);

        var reporte = await servicio.ObtenerVentasPorRangoAsync(fechaInicio, Hoy);

        var listaCompletado = await contexto.Pedido.Where(pedido => pedido.Estado == EstadoPedido.Completado).ToListAsync();
        Assert.Equal(listaCompletado.Count, reporte.CantidadPedido);
        Assert.Equal(listaCompletado.Sum(pedido => (long)pedido.Total), reporte.IngresoTotal);
        Assert.Equal(11, reporte.ListaVentaDiaria.Count);
        Assert.Equal(reporte.IngresoTotal, reporte.ListaVentaDiaria.Sum(dia => dia.IngresoTotal));
    }

    [Fact]
    public async Task ObtenerVentasDelDia_UsaLaFechaActual()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new ReporteServicio(contexto, _baseDatos.ProveedorTiempo);

        var reporte = await servicio.ObtenerVentasDelDiaAsync();

        // Los datos iniciales tienen tres pedidos completados el mismo día (hace 2, 3 y 5 horas).
        Assert.Equal(Hoy, reporte.FechaInicio);
        Assert.Equal(3, reporte.CantidadPedido);
    }

    [Fact]
    public async Task ObtenerVentas_IgnoraPedidoCanceladoNuevo()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicioReporte = new ReporteServicio(contexto, _baseDatos.ProveedorTiempo);
        var antes = await servicioReporte.ObtenerVentasDelDiaAsync();

        var servicioPedido = new PedidoServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicioPedido.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 4 } },
        });
        await servicioPedido.CambiarEstadoPedidoAsync(pedido.IdPedido, EstadoPedido.Cancelado);

        var despues = await new ReporteServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo).ObtenerVentasDelDiaAsync();
        Assert.Equal(antes.IngresoTotal, despues.IngresoTotal);
        Assert.Equal(antes.CantidadPedido, despues.CantidadPedido);
    }

    [Fact]
    public async Task ObtenerProductosMasVendidos_OrdenaPorCantidadYSoloCompletados()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new ReporteServicio(contexto, _baseDatos.ProveedorTiempo);

        var lista = await servicio.ObtenerProductosMasVendidosAsync(null, null, 5);

        Assert.Equal(5, lista.Count);
        Assert.Equal(lista.OrderByDescending(producto => producto.CantidadVendida).Select(producto => producto.CantidadVendida), lista.Select(producto => producto.CantidadVendida));

        var cantidadEsperada = await contexto.DetallePedido
            .Where(detalle => detalle.Pedido.Estado == EstadoPedido.Completado && detalle.IdProducto == lista[0].IdProducto)
            .SumAsync(detalle => detalle.Cantidad);
        Assert.Equal(cantidadEsperada, lista[0].CantidadVendida);
    }

    [Fact]
    public async Task ObtenerVentasPorRango_FechaFinalAnterior_LanzaExcepcionNegocio()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new ReporteServicio(contexto, _baseDatos.ProveedorTiempo);

        await Assert.ThrowsAsync<ExcepcionNegocio>(() => servicio.ObtenerVentasPorRangoAsync(Hoy, Hoy.AddDays(-1)));
    }

    [Fact]
    public async Task ObtenerCantidadPedidos_DevuelveLosCuatroEstados()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new ReporteServicio(contexto, _baseDatos.ProveedorTiempo);

        var reporte = await servicio.ObtenerCantidadPedidosAsync(Hoy.AddDays(-10), Hoy);

        Assert.Equal(4, reporte.ListaPorEstado.Count);
        Assert.Equal(15, reporte.CantidadTotal);
    }
}
