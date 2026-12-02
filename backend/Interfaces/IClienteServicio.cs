using GestionRestaurante.DTOs;

namespace GestionRestaurante.Interfaces;

/// <summary>
/// Operaciones del módulo de clientes.
/// </summary>
public interface IClienteServicio
{
    /// <summary>Busca por nombre, apellidos o teléfono.</summary>
    Task<List<ClienteRespuesta>> ObtenerClientesAsync(string? busqueda, bool? esActivo);

    Task<ClienteRespuesta> ObtenerClientePorIdAsync(int idCliente);

    Task<ClienteRespuesta> RegistrarClienteAsync(CrearClienteSolicitud solicitud);

    Task<ClienteRespuesta> ActualizarClienteAsync(int idCliente, ActualizarClienteSolicitud solicitud);

    Task<ClienteRespuesta> CambiarEstadoClienteAsync(int idCliente, bool esActivo);
}
