using GestionRestaurante.Datos;
using GestionRestaurante.DTOs;
using GestionRestaurante.Entidades;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Servicios;

/// <summary>
/// Módulo de clientes: registrar, modificar, consultar y buscar por nombre o teléfono.
/// </summary>
public class ClienteServicio : IClienteServicio
{
    private readonly ContextoRestaurante _contexto;
    private readonly TimeProvider _proveedorTiempo;

    public ClienteServicio(ContextoRestaurante contexto, TimeProvider proveedorTiempo)
    {
        _contexto = contexto;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<List<ClienteRespuesta>> ObtenerClientesAsync(string? busqueda, bool? esActivo)
    {
        var consulta = _contexto.Cliente.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var patron = UtilidadTexto.CrearPatronContiene(busqueda);
            // Para el teléfono se ignoran guiones y espacios: "8800-1001" encuentra "88001001".
            var soloDigito = new string(busqueda.Where(char.IsDigit).ToArray());
            var patronTelefono = soloDigito.Length > 0 ? UtilidadTexto.CrearPatronContiene(soloDigito) : patron;

            consulta = consulta.Where(cliente =>
                EF.Functions.Like(cliente.Nombre, patron)
                || (cliente.PrimerApellido != null && EF.Functions.Like(cliente.PrimerApellido, patron))
                || (cliente.SegundoApellido != null && EF.Functions.Like(cliente.SegundoApellido, patron))
                || (cliente.Telefono != null && EF.Functions.Like(cliente.Telefono, patronTelefono)));
        }

        if (esActivo.HasValue)
        {
            consulta = consulta.Where(cliente => cliente.EsActivo == esActivo.Value);
        }

        return await ProyectarRespuesta(consulta
                .OrderBy(cliente => cliente.Nombre)
                .ThenBy(cliente => cliente.PrimerApellido))
            .ToListAsync();
    }

    public async Task<ClienteRespuesta> ObtenerClientePorIdAsync(int idCliente)
    {
        var cliente = await ProyectarRespuesta(_contexto.Cliente
                .AsNoTracking()
                .Where(registro => registro.IdCliente == idCliente))
            .FirstOrDefaultAsync();

        return cliente ?? throw new ExcepcionRecursoNoEncontrado("el cliente", idCliente);
    }

    public async Task<ClienteRespuesta> RegistrarClienteAsync(CrearClienteSolicitud solicitud)
    {
        var cliente = new Cliente
        {
            Nombre = UtilidadTexto.NormalizarObligatorio(solicitud.Nombre),
            PrimerApellido = UtilidadTexto.NormalizarOpcional(solicitud.PrimerApellido),
            SegundoApellido = UtilidadTexto.NormalizarOpcional(solicitud.SegundoApellido),
            Telefono = UtilidadTexto.NormalizarOpcional(solicitud.Telefono),
            CorreoElectronico = UtilidadTexto.NormalizarOpcional(solicitud.CorreoElectronico)?.ToLowerInvariant(),
            EsActivo = true,
            FechaCreacion = _proveedorTiempo.GetLocalNow().DateTime,
        };

        _contexto.Cliente.Add(cliente);
        await _contexto.SaveChangesAsync();
        return await ObtenerClientePorIdAsync(cliente.IdCliente);
    }

    public async Task<ClienteRespuesta> ActualizarClienteAsync(int idCliente, ActualizarClienteSolicitud solicitud)
    {
        var cliente = await ObtenerEntidadAsync(idCliente);

        cliente.Nombre = UtilidadTexto.NormalizarObligatorio(solicitud.Nombre);
        cliente.PrimerApellido = UtilidadTexto.NormalizarOpcional(solicitud.PrimerApellido);
        cliente.SegundoApellido = UtilidadTexto.NormalizarOpcional(solicitud.SegundoApellido);
        cliente.Telefono = UtilidadTexto.NormalizarOpcional(solicitud.Telefono);
        cliente.CorreoElectronico = UtilidadTexto.NormalizarOpcional(solicitud.CorreoElectronico)?.ToLowerInvariant();
        cliente.FechaModificacion = _proveedorTiempo.GetLocalNow().DateTime;

        await _contexto.SaveChangesAsync();
        return await ObtenerClientePorIdAsync(idCliente);
    }

    public async Task<ClienteRespuesta> CambiarEstadoClienteAsync(int idCliente, bool esActivo)
    {
        var cliente = await ObtenerEntidadAsync(idCliente);

        if (cliente.EsActivo != esActivo)
        {
            cliente.EsActivo = esActivo;
            cliente.FechaModificacion = _proveedorTiempo.GetLocalNow().DateTime;
            await _contexto.SaveChangesAsync();
        }

        return await ObtenerClientePorIdAsync(idCliente);
    }

    private static IQueryable<ClienteRespuesta> ProyectarRespuesta(IQueryable<Cliente> consulta) =>
        consulta.Select(cliente => new ClienteRespuesta
        {
            IdCliente = cliente.IdCliente,
            Nombre = cliente.Nombre,
            PrimerApellido = cliente.PrimerApellido,
            SegundoApellido = cliente.SegundoApellido,
            NombreCompleto = UtilidadTexto.ConstruirNombreCompleto(cliente.Nombre, cliente.PrimerApellido, cliente.SegundoApellido),
            Telefono = cliente.Telefono,
            CorreoElectronico = cliente.CorreoElectronico,
            EsActivo = cliente.EsActivo,
            FechaCreacion = cliente.FechaCreacion,
            FechaModificacion = cliente.FechaModificacion,
            CantidadPedido = cliente.ListaPedido.Count,
        });

    private async Task<Cliente> ObtenerEntidadAsync(int idCliente) =>
        await _contexto.Cliente.FirstOrDefaultAsync(cliente => cliente.IdCliente == idCliente)
        ?? throw new ExcepcionRecursoNoEncontrado("el cliente", idCliente);
}
