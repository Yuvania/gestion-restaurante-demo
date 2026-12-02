using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Pruebas.Utilidades;
using GestionRestaurante.Servicios;

namespace GestionRestaurante.Pruebas.Unitarias;

/// <summary>
/// Pruebas de los módulos de categorías, productos, clientes y mesas.
/// </summary>
public class CatalogoServicioPruebas : IDisposable
{
    private readonly BaseDatosEnMemoria _baseDatos = new();

    public void Dispose() => _baseDatos.Dispose();

    [Fact]
    public async Task RegistrarCategoria_NombreRepetido_LanzaConflicto()
    {
        var servicio = new CategoriaServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);

        await Assert.ThrowsAsync<ExcepcionConflicto>(() =>
            servicio.RegistrarCategoriaAsync(new CrearCategoriaSolicitud { Nombre = "bebidas" }));
    }

    [Fact]
    public async Task CambiarEstadoCategoria_DesactivaYRegistraFechaModificacion()
    {
        var servicio = new CategoriaServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);
        var categoria = (await servicio.ObtenerCategoriasAsync("Postres", null)).Single();

        var resultado = await servicio.CambiarEstadoCategoriaAsync(categoria.IdCategoria, false);

        Assert.False(resultado.EsActivo);
        Assert.Equal(ProveedorTiempoFijo.FechaPorDefecto, resultado.FechaModificacion);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public async Task ActualizarPrecio_NoPositivo_LanzaExcepcionNegocio(int precio)
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new ProductoServicio(contexto, _baseDatos.ProveedorTiempo);
        var idProducto = await ConsultaDato.ObtenerIdProductoAsync(contexto, "Café chorreado");

        await Assert.ThrowsAsync<ExcepcionNegocio>(() => servicio.ActualizarPrecioAsync(idProducto, precio));
    }

    [Fact]
    public async Task RegistrarProducto_CategoriaInactiva_LanzaExcepcionNegocio()
    {
        var servicioCategoria = new CategoriaServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);
        var categoria = (await servicioCategoria.ObtenerCategoriasAsync("Postres", null)).Single();
        await servicioCategoria.CambiarEstadoCategoriaAsync(categoria.IdCategoria, false);

        var servicio = new ProductoServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);
        await Assert.ThrowsAsync<ExcepcionNegocio>(() => servicio.RegistrarProductoAsync(new CrearProductoSolicitud
        {
            IdCategoria = categoria.IdCategoria,
            Nombre = "Cajeta de coco",
            Precio = 120000,
        }));
    }

    [Fact]
    public async Task ObtenerProductos_BuscaPorNombre()
    {
        var servicio = new ProductoServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);

        var lista = await servicio.ObtenerProductosAsync("casado", null, null);

        Assert.Equal(2, lista.Count);
        Assert.All(lista, producto => Assert.Contains("Casado", producto.Nombre));
    }

    [Fact]
    public async Task ObtenerClientes_BuscaPorTelefonoConGuion()
    {
        var servicio = new ClienteServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);

        var lista = await servicio.ObtenerClientesAsync("8800-1003", null);

        var cliente = Assert.Single(lista);
        Assert.Equal("María Vargas Castro", cliente.NombreCompleto);
    }

    [Fact]
    public async Task RegistrarMesa_NumeroRepetido_LanzaConflicto()
    {
        var servicio = new MesaServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);

        await Assert.ThrowsAsync<ExcepcionConflicto>(() =>
            servicio.RegistrarMesaAsync(new CrearMesaSolicitud { NumeroMesa = 1, Capacidad = 4 }));
    }

    [Fact]
    public async Task ObtenerMesasDisponibles_FiltraPorCapacidad()
    {
        var servicio = new MesaServicio(_baseDatos.CrearContexto(), _baseDatos.ProveedorTiempo);

        var lista = await servicio.ObtenerMesasDisponiblesAsync(4);

        Assert.NotEmpty(lista);
        Assert.All(lista, mesa =>
        {
            Assert.True(mesa.Capacidad >= 4);
            Assert.Equal(EstadoMesa.Disponible, mesa.Estado);
        });
    }

    [Fact]
    public async Task CambiarEstadoMesa_ConPedidoActivo_LanzaConflicto()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new MesaServicio(contexto, _baseDatos.ProveedorTiempo);
        var idMesa = await ConsultaDato.ObtenerIdMesaAsync(contexto, 3);

        await Assert.ThrowsAsync<ExcepcionConflicto>(() => servicio.CambiarEstadoMesaAsync(idMesa, EstadoMesa.Inactiva));
    }

    [Fact]
    public async Task CambiarEstadoMesa_Inactiva_SincronizaEsActivo()
    {
        await using var contexto = _baseDatos.CrearContexto();
        var servicio = new MesaServicio(contexto, _baseDatos.ProveedorTiempo);
        var idMesa = await ConsultaDato.ObtenerIdMesaAsync(contexto, 7);

        var mesa = await servicio.CambiarEstadoMesaAsync(idMesa, EstadoMesa.Inactiva);

        Assert.Equal(EstadoMesa.Inactiva, mesa.Estado);
        Assert.False(mesa.EsActivo);
    }
}
