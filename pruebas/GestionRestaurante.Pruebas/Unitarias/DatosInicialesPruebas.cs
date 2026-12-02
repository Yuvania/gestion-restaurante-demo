using GestionRestaurante.Datos;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Pruebas.Utilidades;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Pruebas.Unitarias;

public class DatosInicialesPruebas
{
    [Fact]
    public async Task CargarAsync_CreaLasCantidadesEsperadas()
    {
        using var baseDatos = new BaseDatosEnMemoria();
        await using var contexto = baseDatos.CrearContexto();

        Assert.Equal(5, await contexto.Categoria.CountAsync());
        Assert.Equal(20, await contexto.Producto.CountAsync());
        Assert.Equal(10, await contexto.Cliente.CountAsync());
        Assert.Equal(8, await contexto.Mesa.CountAsync());
        Assert.Equal(15, await contexto.Pedido.CountAsync());
        Assert.True(await contexto.DetallePedido.CountAsync() >= 15);

        var listaEstado = await contexto.Pedido.Select(pedido => pedido.Estado).Distinct().ToListAsync();
        Assert.Equal(4, listaEstado.Count);
    }

    [Fact]
    public async Task CargarAsync_SegundaVez_NoDuplicaDatos()
    {
        using var baseDatos = new BaseDatosEnMemoria();
        await using var contexto = baseDatos.CrearContexto();

        var seCargo = await DatosIniciales.CargarAsync(contexto, baseDatos.ProveedorTiempo);

        Assert.False(seCargo);
        Assert.Equal(5, await contexto.Categoria.CountAsync());
        Assert.Equal(15, await contexto.Pedido.CountAsync());
    }

    [Fact]
    public async Task CargarAsync_TotalesYMesasSonConsistentes()
    {
        using var baseDatos = new BaseDatosEnMemoria();
        await using var contexto = baseDatos.CrearContexto();

        var listaPedido = await contexto.Pedido.Include(pedido => pedido.ListaDetallePedido).ToListAsync();
        foreach (var pedido in listaPedido)
        {
            Assert.Equal(pedido.ListaDetallePedido.Sum(detalle => detalle.Subtotal), pedido.Total);
            Assert.All(pedido.ListaDetallePedido, detalle => Assert.Equal(detalle.Cantidad * detalle.PrecioUnitario, detalle.Subtotal));
        }

        var listaMesaOcupada = await contexto.Mesa.Where(mesa => mesa.Estado == EstadoMesa.Ocupada).Select(mesa => mesa.IdMesa).ToListAsync();
        var listaMesaConPedidoActivo = await contexto.Pedido
            .Where(pedido => pedido.IdMesa != null && (pedido.Estado == EstadoPedido.Pendiente || pedido.Estado == EstadoPedido.EnPreparacion))
            .Select(pedido => pedido.IdMesa!.Value)
            .ToListAsync();
        Assert.Equal(listaMesaConPedidoActivo.Order(), listaMesaOcupada.Order());
    }
}
