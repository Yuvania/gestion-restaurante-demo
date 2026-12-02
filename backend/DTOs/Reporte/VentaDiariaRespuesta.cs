namespace GestionRestaurante.DTOs;

/// <summary>
/// Ventas de un día (solo pedidos completados). Importes en céntimos de colón.
/// </summary>
public class VentaDiariaRespuesta
{
    public DateOnly Fecha { get; set; }

    public int CantidadPedido { get; set; }

    public long IngresoTotal { get; set; }
}
