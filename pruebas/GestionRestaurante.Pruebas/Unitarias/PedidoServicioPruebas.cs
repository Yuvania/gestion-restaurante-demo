using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Pruebas.Utilidades;
using GestionRestaurante.Servicios;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Pruebas.Unitarias;

public class PedidoServicioPruebas : IDisposable
{
    private readonly BaseDatosEnMemoria _baseDatos = new();

    public void Dispose() => _baseDatos.Dispose();

    private PedidoServicio CrearServicio(out Datos.ContextoRestaurante contexto)
    {
        contexto = _baseDatos.CrearContexto();
        return new PedidoServicio(contexto, _baseDatos.ProveedorTiempo);
    }

    [Fact]
    public async Task RegistrarPedido_ConVariosProductos_CalculaSubtotalesYTotal()
    {
        var servicio = CrearServicio(out var contexto);
        var idCasado = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Casado con bistec");
        var idFresco = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Fresco natural de cas");

        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle =
            {
                new AgregarDetallePedidoSolicitud { IdProducto = idCasado, Cantidad = 2 },
                new AgregarDetallePedidoSolicitud { IdProducto = idFresco, Cantidad = 3 },
            },
        });

        Assert.Equal(EstadoPedido.Pendiente, pedido.Estado);
        Assert.Equal(2, pedido.ListaDetalle.Count);
        Assert.Equal(1100000, pedido.ListaDetalle.Single(detalle => detalle.IdProducto == idCasado).Subtotal);
        Assert.Equal(450000, pedido.ListaDetalle.Single(detalle => detalle.IdProducto == idFresco).Subtotal);
        Assert.Equal(1550000, pedido.Total);
        Assert.Equal(5, pedido.CantidadProducto);
    }

    [Fact]
    public async Task RegistrarPedido_ConMesaDisponible_OcupaLaMesa()
    {
        var servicio = CrearServicio(out var contexto);
        var idMesa = await ConsultaDato.ObtenerIdMesaAsync(contexto, 1);
        var idProducto = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");

        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            IdMesa = idMesa,
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idProducto, Cantidad = 1 } },
        });

        await using var contextoVerificacion = _baseDatos.CrearContexto();
        var mesa = await contextoVerificacion.Mesa.SingleAsync(registro => registro.IdMesa == idMesa);
        Assert.Equal(EstadoMesa.Ocupada, mesa.Estado);
        Assert.Equal(1, pedido.NumeroMesa);
    }

    [Fact]
    public async Task RegistrarPedido_MesaConPedidoActivo_LanzaConflicto()
    {
        var servicio = CrearServicio(out var contexto);
        // La mesa 3 tiene un pedido EnPreparacion en los datos iniciales.
        var idMesa = await ConsultaDato.ObtenerIdMesaAsync(contexto, 3);
        var idProducto = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");

        var excepcion = await Assert.ThrowsAsync<ExcepcionConflicto>(() => servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            IdMesa = idMesa,
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idProducto, Cantidad = 1 } },
        }));

        Assert.Contains("ya tiene el pedido", excepcion.Message);
    }

    [Fact]
    public async Task RegistrarPedido_MesaInactiva_LanzaExcepcionNegocio()
    {
        var servicio = CrearServicio(out var contexto);
        var idMesa = await ConsultaDato.ObtenerIdMesaAsync(contexto, 8);
        var idProducto = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");

        await Assert.ThrowsAsync<ExcepcionNegocio>(() => servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            IdMesa = idMesa,
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idProducto, Cantidad = 1 } },
        }));
    }

    [Fact]
    public async Task RegistrarPedido_ProductoInactivo_LanzaExcepcionNegocio()
    {
        var servicio = CrearServicio(out var contexto);
        var idQueque = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Queque seco");

        var excepcion = await Assert.ThrowsAsync<ExcepcionNegocio>(() => servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idQueque, Cantidad = 1 } },
        }));

        Assert.Contains("inactivo", excepcion.Message);
    }

    [Fact]
    public async Task RegistrarPedido_ProductoDeCategoriaInactiva_LanzaExcepcionNegocio()
    {
        var servicio = CrearServicio(out var contexto);
        var categoria = await contexto.Categoria.SingleAsync(registro => registro.Nombre == "Postres");
        categoria.EsActivo = false;
        await contexto.SaveChangesAsync();
        var idTresLeches = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Tres leches");

        var excepcion = await Assert.ThrowsAsync<ExcepcionNegocio>(() => servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idTresLeches, Cantidad = 1 } },
        }));

        Assert.Contains("categoría inactiva", excepcion.Message);
    }

    [Fact]
    public async Task ActualizarPrecioProducto_NoCambiaElPrecioUnitarioDelPedido()
    {
        var servicio = CrearServicio(out var contexto);
        var idCasado = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Casado con bistec");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idCasado, Cantidad = 2 } },
        });

        var productoServicio = new ProductoServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);
        await productoServicio.ActualizarPrecioAsync(idCasado, 990000);

        var pedidoConsultado = await new PedidoServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo)
            .ObtenerPedidoPorIdAsync(pedido.IdPedido);
        Assert.Equal(550000, pedidoConsultado.ListaDetalle.Single().PrecioUnitario);
        Assert.Equal(1100000, pedidoConsultado.Total);
    }

    [Fact]
    public async Task AgregarYActualizarDetalle_RecalculaElTotal()
    {
        var servicio = CrearServicio(out var contexto);
        var idCasado = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Casado con bistec");
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idCasado, Cantidad = 1 } },
        });

        pedido = await servicio.AgregarDetalleAsync(pedido.IdPedido, new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 2 });
        Assert.Equal(550000 + 240000, pedido.Total);

        var idDetalleCafe = pedido.ListaDetalle.Single(detalle => detalle.IdProducto == idCafe).IdDetallePedido;
        pedido = await servicio.ActualizarDetalleAsync(pedido.IdPedido, idDetalleCafe, new ActualizarDetallePedidoSolicitud { Cantidad = 5 });
        Assert.Equal(550000 + 600000, pedido.Total);
    }

    [Fact]
    public async Task AgregarDetalle_MismoProducto_SumaLaCantidadEnLaMismaLinea()
    {
        var servicio = CrearServicio(out var contexto);
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 1 } },
        });

        pedido = await servicio.AgregarDetalleAsync(pedido.IdPedido, new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 2 });

        var detalle = Assert.Single(pedido.ListaDetalle);
        Assert.Equal(3, detalle.Cantidad);
        Assert.Equal(360000, pedido.Total);
    }

    [Fact]
    public async Task EliminarDetalle_PedidoPendiente_RecalculaElTotal()
    {
        var servicio = CrearServicio(out var contexto);
        var idCasado = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Casado con bistec");
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle =
            {
                new AgregarDetallePedidoSolicitud { IdProducto = idCasado, Cantidad = 1 },
                new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 1 },
            },
        });
        var idDetalleCafe = pedido.ListaDetalle.Single(detalle => detalle.IdProducto == idCafe).IdDetallePedido;

        pedido = await servicio.EliminarDetalleAsync(pedido.IdPedido, idDetalleCafe);

        Assert.Single(pedido.ListaDetalle);
        Assert.Equal(550000, pedido.Total);
    }

    [Fact]
    public async Task EliminarDetalle_PedidoEnPreparacion_LanzaExcepcionNegocio()
    {
        var servicio = CrearServicio(out var contexto);
        var idCasado = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Casado con bistec");
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle =
            {
                new AgregarDetallePedidoSolicitud { IdProducto = idCasado, Cantidad = 1 },
                new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 1 },
            },
        });
        await servicio.CambiarEstadoPedidoAsync(pedido.IdPedido, EstadoPedido.EnPreparacion);

        await Assert.ThrowsAsync<ExcepcionNegocio>(() =>
            servicio.EliminarDetalleAsync(pedido.IdPedido, pedido.ListaDetalle[0].IdDetallePedido));
    }

    [Fact]
    public async Task EliminarDetalle_UltimoProducto_LanzaExcepcionNegocio()
    {
        var servicio = CrearServicio(out var contexto);
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 1 } },
        });

        await Assert.ThrowsAsync<ExcepcionNegocio>(() =>
            servicio.EliminarDetalleAsync(pedido.IdPedido, pedido.ListaDetalle[0].IdDetallePedido));
    }

    [Theory]
    [InlineData(EstadoPedido.Completado)]
    [InlineData(EstadoPedido.Cancelado)]
    public async Task CambiarEstado_CompletarOCancelar_LiberaLaMesa(EstadoPedido estadoFinal)
    {
        var servicio = CrearServicio(out var contexto);
        var idMesa = await ConsultaDato.ObtenerIdMesaAsync(contexto, 2);
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            IdMesa = idMesa,
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 1 } },
        });

        var pedidoFinal = await servicio.CambiarEstadoPedidoAsync(pedido.IdPedido, estadoFinal);

        await using var contextoVerificacion = _baseDatos.CrearContexto();
        var mesa = await contextoVerificacion.Mesa.SingleAsync(registro => registro.IdMesa == idMesa);
        Assert.Equal(estadoFinal, pedidoFinal.Estado);
        Assert.Equal(EstadoMesa.Disponible, mesa.Estado);
        Assert.Empty(pedidoFinal.ListaEstadoSiguiente);
    }

    [Fact]
    public async Task PedidoCompletado_NoSePuedeModificar()
    {
        var servicio = CrearServicio(out var contexto);
        var idCafe = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");
        var pedido = await servicio.RegistrarPedidoAsync(new CrearPedidoSolicitud
        {
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 1 } },
        });
        await servicio.CambiarEstadoPedidoAsync(pedido.IdPedido, EstadoPedido.Completado);

        await Assert.ThrowsAsync<ExcepcionNegocio>(() =>
            servicio.AgregarDetalleAsync(pedido.IdPedido, new AgregarDetallePedidoSolicitud { IdProducto = idCafe, Cantidad = 1 }));
        await Assert.ThrowsAsync<ExcepcionNegocio>(() =>
            servicio.CambiarEstadoPedidoAsync(pedido.IdPedido, EstadoPedido.Cancelado));
    }

    [Fact]
    public async Task ObtenerPedidos_FiltraPorEstado()
    {
        var servicio = CrearServicio(out _);

        var listaCompletado = await servicio.ObtenerPedidosAsync(new FiltroPedidoSolicitud { Estado = EstadoPedido.Completado });

        Assert.NotEmpty(listaCompletado);
        Assert.All(listaCompletado, pedido => Assert.Equal(EstadoPedido.Completado, pedido.Estado));
    }
}
