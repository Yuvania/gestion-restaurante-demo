using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Filtros opcionales del historial de pedidos (se envían en la cadena de consulta).
/// </summary>
public class FiltroPedidoSolicitud
{
    public EstadoPedido? Estado { get; set; }

    /// <summary>Primer día del rango (aaaa-mm-dd), inclusive.</summary>
    public DateOnly? FechaInicio { get; set; }

    /// <summary>Último día del rango (aaaa-mm-dd), inclusive.</summary>
    public DateOnly? FechaFin { get; set; }

    public int? IdCliente { get; set; }

    public int? IdMesa { get; set; }
}
