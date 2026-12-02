using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Cantidad de pedidos en un estado.
/// </summary>
public class CantidadPedidoPorEstadoRespuesta
{
    public EstadoPedido Estado { get; set; }

    public int CantidadPedido { get; set; }
}
