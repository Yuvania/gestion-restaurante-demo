using GestionRestaurante.DTOs;
using GestionRestaurante.Enumeraciones;

namespace GestionRestaurante.Interfaces;

/// <summary>
/// Operaciones del módulo de mesas.
/// </summary>
public interface IMesaServicio
{
    Task<List<MesaRespuesta>> ObtenerMesasAsync(EstadoMesa? estado);

    /// <summary>Mesas disponibles con capacidad igual o mayor a la indicada.</summary>
    Task<List<MesaRespuesta>> ObtenerMesasDisponiblesAsync(int? capacidadMinima);

    Task<MesaRespuesta> ObtenerMesaPorIdAsync(int idMesa);

    Task<MesaRespuesta> RegistrarMesaAsync(CrearMesaSolicitud solicitud);

    Task<MesaRespuesta> ActualizarMesaAsync(int idMesa, ActualizarMesaSolicitud solicitud);

    Task<MesaRespuesta> CambiarEstadoMesaAsync(int idMesa, EstadoMesa estado);
}
