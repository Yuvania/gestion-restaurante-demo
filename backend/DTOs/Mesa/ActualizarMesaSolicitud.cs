using System.ComponentModel.DataAnnotations;
using GestionRestaurante.Validaciones;

namespace GestionRestaurante.DTOs;

/// <summary>
/// Datos para modificar el número y la capacidad de una mesa.
/// </summary>
public class ActualizarMesaSolicitud
{
    [Range(1, 999, ErrorMessage = "El número de mesa debe estar entre 1 y 999.")]
    public int NumeroMesa { get; set; }

    [Range(ReglaNegocio.CapacidadMinimaMesa, ReglaNegocio.CapacidadMaximaMesa, ErrorMessage = "La capacidad debe estar entre 1 y 30 personas.")]
    public int Capacidad { get; set; }
}
