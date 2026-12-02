using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.Pruebas.Unitarias;

public class ReglaEstadoPedidoPruebas
{
    [Theory]
    [InlineData(EstadoPedido.Pendiente, EstadoPedido.EnPreparacion, true)]
    [InlineData(EstadoPedido.Pendiente, EstadoPedido.Completado, true)]
    [InlineData(EstadoPedido.Pendiente, EstadoPedido.Cancelado, true)]
    [InlineData(EstadoPedido.EnPreparacion, EstadoPedido.Completado, true)]
    [InlineData(EstadoPedido.EnPreparacion, EstadoPedido.Cancelado, true)]
    [InlineData(EstadoPedido.EnPreparacion, EstadoPedido.Pendiente, false)]
    [InlineData(EstadoPedido.Completado, EstadoPedido.Cancelado, false)]
    [InlineData(EstadoPedido.Completado, EstadoPedido.Pendiente, false)]
    [InlineData(EstadoPedido.Cancelado, EstadoPedido.Completado, false)]
    public void EsTransicionValida_RespetaElFlujoDeEstados(EstadoPedido estadoActual, EstadoPedido estadoNuevo, bool esperado)
    {
        Assert.Equal(esperado, ReglaEstadoPedido.EsTransicionValida(estadoActual, estadoNuevo));
    }

    [Theory]
    [InlineData(EstadoPedido.Pendiente, true)]
    [InlineData(EstadoPedido.EnPreparacion, true)]
    [InlineData(EstadoPedido.Completado, false)]
    [InlineData(EstadoPedido.Cancelado, false)]
    public void PermiteModificar_SoloPedidosActivos(EstadoPedido estado, bool esperado)
    {
        Assert.Equal(esperado, ReglaEstadoPedido.PermiteModificar(estado));
    }

    [Theory]
    [InlineData(EstadoPedido.Pendiente, true)]
    [InlineData(EstadoPedido.EnPreparacion, false)]
    [InlineData(EstadoPedido.Completado, false)]
    public void PermiteEliminarDetalle_SoloPendiente(EstadoPedido estado, bool esperado)
    {
        Assert.Equal(esperado, ReglaEstadoPedido.PermiteEliminarDetalle(estado));
    }
}
