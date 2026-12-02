using GestionRestaurante.Entidades;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.Servicios;

/// <summary>
/// Cálculos de importes de un pedido. Todos los importes son enteros en céntimos de colón,
/// por lo que no hay errores de redondeo. Estos cálculos solo se hacen en el backend.
/// </summary>
public static class CalculadoraPedido
{
    /// <summary>Subtotal de una línea: cantidad × precio unitario.</summary>
    public static int CalcularSubtotal(int cantidad, int precioUnitario)
    {
        if (cantidad < ReglaNegocio.CantidadMinima)
        {
            throw new ExcepcionNegocio("La cantidad debe ser mayor que cero.");
        }

        if (precioUnitario < ReglaNegocio.PrecioMinimo)
        {
            throw new ExcepcionNegocio("El precio unitario debe ser mayor que cero.");
        }

        var subtotal = (long)cantidad * precioUnitario;
        if (subtotal > int.MaxValue)
        {
            throw new ExcepcionNegocio("El subtotal de la línea supera el monto máximo permitido.");
        }

        return (int)subtotal;
    }

    /// <summary>Total del pedido: suma de los subtotales de sus líneas.</summary>
    public static int CalcularTotalPedido(IEnumerable<DetallePedido> listaDetalle)
    {
        var total = listaDetalle.Sum(detalle => (long)detalle.Subtotal);
        if (total > int.MaxValue)
        {
            throw new ExcepcionNegocio("El total del pedido supera el monto máximo permitido.");
        }

        return (int)total;
    }
}
