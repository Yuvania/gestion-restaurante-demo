using GestionRestaurante.Entidades;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Servicios;

namespace GestionRestaurante.Pruebas.Unitarias;

public class CalculadoraPedidoPruebas
{
    [Theory]
    [InlineData(1, 550000, 550000)]
    [InlineData(3, 150000, 450000)]
    [InlineData(10, 1, 10)]
    public void CalcularSubtotal_MultiplicaCantidadPorPrecioUnitario(int cantidad, int precioUnitario, int subtotalEsperado)
    {
        var subtotal = CalculadoraPedido.CalcularSubtotal(cantidad, precioUnitario);

        Assert.Equal(subtotalEsperado, subtotal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void CalcularSubtotal_CantidadNoPositiva_LanzaExcepcionNegocio(int cantidad)
    {
        var excepcion = Assert.Throws<ExcepcionNegocio>(() => CalculadoraPedido.CalcularSubtotal(cantidad, 100));

        Assert.Equal("La cantidad debe ser mayor que cero.", excepcion.Message);
    }

    [Fact]
    public void CalcularSubtotal_PrecioCero_LanzaExcepcionNegocio()
    {
        Assert.Throws<ExcepcionNegocio>(() => CalculadoraPedido.CalcularSubtotal(1, 0));
    }

    [Fact]
    public void CalcularSubtotal_ResultadoDesbordaEntero_LanzaExcepcionNegocio()
    {
        Assert.Throws<ExcepcionNegocio>(() => CalculadoraPedido.CalcularSubtotal(999, int.MaxValue / 2));
    }

    [Fact]
    public void CalcularTotalPedido_SumaLosSubtotales()
    {
        var listaDetalle = new List<DetallePedido>
        {
            new() { Cantidad = 2, PrecioUnitario = 550000, Subtotal = 1100000 },
            new() { Cantidad = 3, PrecioUnitario = 150000, Subtotal = 450000 },
            new() { Cantidad = 1, PrecioUnitario = 250000, Subtotal = 250000 },
        };

        var total = CalculadoraPedido.CalcularTotalPedido(listaDetalle);

        Assert.Equal(1800000, total);
    }

    [Fact]
    public void CalcularTotalPedido_SinDetalles_DevuelveCero()
    {
        Assert.Equal(0, CalculadoraPedido.CalcularTotalPedido(new List<DetallePedido>()));
    }
}
