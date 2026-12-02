using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Datos para registrar una mesa. Se crea en estado Disponible.
/// </summary>
public class CrearMesaSolicitud
{
    [Range(1, 999, ErrorMessage = "El número de mesa debe estar entre 1 y 999.")]
    public int NumeroMesa { get; set; }

    [Range(ReglaNegocio.CapacidadMinimaMesa, ReglaNegocio.CapacidadMaximaMesa, ErrorMessage = "La capacidad debe estar entre 1 y 30 personas.")]
    public int Capacidad { get; set; }
}
