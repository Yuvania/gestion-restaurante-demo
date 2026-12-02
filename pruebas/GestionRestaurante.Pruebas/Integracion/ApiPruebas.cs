using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Pruebas.Utilidades;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Pruebas.Integracion;

/// <summary>
/// Pruebas de integración: levantan la API completa con una base SQLite temporal
/// y la consumen por HTTP igual que el frontend.
/// </summary>
public class ApiPruebas : IClassFixture<FabricaAplicacionPrueba>
{
    private static readonly JsonSerializerOptions OpcionJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly HttpClient _cliente;

    public ApiPruebas(FabricaAplicacionPrueba fabrica)
    {
        _cliente = fabrica.CreateClient();
    }

    [Fact]
    public async Task ObtenerCategorias_DevuelveLasCincoCategoriasIniciales()
    {
        var lista = await _cliente.GetFromJsonAsync<List<CategoriaRespuesta>>("/api/categorias", OpcionJson);

        Assert.NotNull(lista);
        Assert.True(lista.Count >= 5);
        Assert.Contains(lista, categoria => categoria.Nombre == "Bebidas");
    }

    [Fact]
    public async Task RegistrarPedido_ConMultiplesProductos_DevuelveCreadoConTotales()
    {
        var listaProducto = await _cliente.GetFromJsonAsync<List<ProductoRespuesta>>("/api/productos?esActivo=true", OpcionJson);
        var casado = listaProducto!.Single(producto => producto.Nombre == "Casado con pollo");
        var fresco = listaProducto!.Single(producto => producto.Nombre == "Fresco natural de cas");

        var respuesta = await _cliente.PostAsJsonAsync("/api/pedidos", new CrearPedidoSolicitud
        {
            Observaciones = "Prueba de integración",
            ListaDetalle =
            {
                new AgregarDetallePedidoSolicitud { IdProducto = casado.IdProducto, Cantidad = 2 },
                new AgregarDetallePedidoSolicitud { IdProducto = fresco.IdProducto, Cantidad = 2 },
            },
        }, OpcionJson);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.NotNull(respuesta.Headers.Location);
        var pedido = await respuesta.Content.ReadFromJsonAsync<PedidoRespuesta>(OpcionJson);
        Assert.Equal((casado.Precio * 2) + (fresco.Precio * 2), pedido!.Total);
        Assert.Equal(EstadoPedido.Pendiente, pedido.Estado);
    }

    [Fact]
    public async Task FlujoPedidoConMesa_OcupaYLiberaLaMesa()
    {
        var listaMesa = await _cliente.GetFromJsonAsync<List<MesaRespuesta>>("/api/mesas/disponibles", OpcionJson);
        var mesa = listaMesa!.First();
        var listaProducto = await _cliente.GetFromJsonAsync<List<ProductoRespuesta>>("/api/productos?nombre=Café", OpcionJson);

        var respuestaCreacion = await _cliente.PostAsJsonAsync("/api/pedidos", new CrearPedidoSolicitud
        {
            IdMesa = mesa.IdMesa,
            ListaDetalle = { new AgregarDetallePedidoSolicitud { IdProducto = listaProducto!.First().IdProducto, Cantidad = 1 } },
        }, OpcionJson);
        var pedido = await respuestaCreacion.Content.ReadFromJsonAsync<PedidoRespuesta>(OpcionJson);

        var mesaOcupada = await _cliente.GetFromJsonAsync<MesaRespuesta>($"/api/mesas/{mesa.IdMesa}", OpcionJson);
        Assert.Equal(EstadoMesa.Ocupada, mesaOcupada!.Estado);
        Assert.Equal(pedido!.IdPedido, mesaOcupada.IdPedidoActivo);

        var respuestaEstado = await _cliente.PatchAsJsonAsync($"/api/pedidos/{pedido.IdPedido}/estado",
            new CambiarEstadoPedidoSolicitud { Estado = EstadoPedido.Completado }, OpcionJson);
        Assert.Equal(HttpStatusCode.OK, respuestaEstado.StatusCode);

        var mesaLiberada = await _cliente.GetFromJsonAsync<MesaRespuesta>($"/api/mesas/{mesa.IdMesa}", OpcionJson);
        Assert.Equal(EstadoMesa.Disponible, mesaLiberada!.Estado);
        Assert.Null(mesaLiberada.IdPedidoActivo);
    }

    [Fact]
    public async Task RegistrarProducto_DatosInvalidos_DevuelveErroresEnEspanol()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/productos", new { idCategoria = 1, nombre = "", precio = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal("La solicitud contiene datos inválidos.", problema!.Title);
        Assert.Contains(problema.Errors.SelectMany(error => error.Value), mensaje => mensaje == "El precio debe ser mayor que cero.");
    }

    [Fact]
    public async Task ObtenerPedido_Inexistente_DevuelveNoEncontrado()
    {
        var respuesta = await _cliente.GetAsync("/api/pedidos/99999");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("No se encontró el pedido con el identificador 99999.", problema!.Detail);
    }

    [Fact]
    public async Task ObtenerReportes_DevuelvenDatosDeSqlite()
    {
        var reporteVenta = await _cliente.GetFromJsonAsync<ReporteVentaRespuesta>("/api/reportes/ventas", OpcionJson);
        var listaMasVendido = await _cliente.GetFromJsonAsync<List<ProductoMasVendidoRespuesta>>("/api/reportes/productos-mas-vendidos?cantidad=5", OpcionJson);
        var resumen = await _cliente.GetFromJsonAsync<ResumenPanelRespuesta>("/api/reportes/resumen", OpcionJson);

        Assert.NotNull(reporteVenta);
        Assert.Single(reporteVenta.ListaVentaDiaria);
        Assert.NotEmpty(listaMasVendido!);
        Assert.True(resumen!.CantidadProductoActivo >= 19);
    }

    [Fact]
    public async Task Swagger_PublicaLaDocumentacion()
    {
        var respuesta = await _cliente.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var contenido = await respuesta.Content.ReadAsStringAsync();
        Assert.Contains("/api/pedidos/{id}/estado", contenido);
    }
}
