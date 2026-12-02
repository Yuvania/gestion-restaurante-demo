namespace GestionRestaurante.Entidades;

/// <summary>
/// Cliente del restaurante. Se puede asociar opcionalmente a un pedido. Tabla: Cliente.
/// </summary>
public class Cliente
{
    public int IdCliente { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? PrimerApellido { get; set; }

    public string? SegundoApellido { get; set; }

    public string? Telefono { get; set; }

    public string? CorreoElectronico { get; set; }

    public bool EsActivo { get; set; } = true;

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public ICollection<Pedido> ListaPedido { get; set; } = new List<Pedido>();
}
