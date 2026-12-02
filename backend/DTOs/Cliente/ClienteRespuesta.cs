namespace GestionRestaurante.DTOs;

/// <summary>
/// Cliente devuelto por la API.
/// </summary>
public class ClienteRespuesta
{
    public int IdCliente { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? PrimerApellido { get; set; }

    public string? SegundoApellido { get; set; }

    /// <summary>Nombre y apellidos en una sola cadena.</summary>
    public string NombreCompleto { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public string? CorreoElectronico { get; set; }

    public bool EsActivo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>Cantidad de pedidos asociados al cliente (cualquier estado).</summary>
    public int CantidadPedido { get; set; }
}
