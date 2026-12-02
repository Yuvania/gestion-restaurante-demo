using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.Entidades;

/// <summary>
/// Mesa del salón. El número de mesa es único. Tabla: Mesa.
/// </summary>
public class Mesa
{
    public int IdMesa { get; set; }

    public int NumeroMesa { get; set; }

    public int Capacidad { get; set; }

    public EstadoMesa Estado { get; set; } = EstadoMesa.Disponible;

    /// <summary>Se mantiene sincronizado con el estado: es falso solo cuando la mesa está Inactiva.</summary>
    public bool EsActivo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public ICollection<Pedido> ListaPedido { get; set; } = new List<Pedido>();
}
