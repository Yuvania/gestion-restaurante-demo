using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Nuevo estado de una mesa: Disponible, Ocupada o Inactiva.
/// </summary>
public class CambiarEstadoMesaSolicitud
{
    [Required(ErrorMessage = "El estado de la mesa es obligatorio (Disponible, Ocupada o Inactiva).")]
    public EstadoMesa? Estado { get; set; }
}
