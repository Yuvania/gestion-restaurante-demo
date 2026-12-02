using System.ComponentModel.DataAnnotations;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Solicitud para activar o desactivar un registro (categoría, producto o cliente).
/// </summary>
public class CambiarEstadoActivoSolicitud
{
    [Required(ErrorMessage = "Debe indicar si el registro queda activo (true) o inactivo (false).")]
    public bool? EsActivo { get; set; }
}
