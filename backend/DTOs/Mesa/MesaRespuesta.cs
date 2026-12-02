using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Mesa devuelta por la API.
/// </summary>
public class MesaRespuesta
{
    public int IdMesa { get; set; }

    public int NumeroMesa { get; set; }

    public int Capacidad { get; set; }

    public EstadoMesa Estado { get; set; }

    public bool EsActivo { get; set; }

    public DateTime FechaCreacion { get; set; }

    /// <summary>Pedido Pendiente o EnPreparacion que ocupa la mesa, si existe.</summary>
    public int? IdPedidoActivo { get; set; }
}
