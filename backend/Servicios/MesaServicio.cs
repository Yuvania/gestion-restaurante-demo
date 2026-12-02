using GestionRestaurante.Datos;
using GestionRestaurante.DTOs;
using GestionRestaurante.Entidades;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Servicios;

/// <summary>
/// Módulo de mesas: registrar, modificar, configurar capacidad, consultar disponibilidad
/// y administrar estados (Disponible, Ocupada, Inactiva).
/// </summary>
public class MesaServicio : IMesaServicio
{
    private readonly ContextoRestaurante _contexto;
    private readonly TimeProvider _proveedorTiempo;

    public MesaServicio(ContextoRestaurante contexto, TimeProvider proveedorTiempo)
    {
        _contexto = contexto;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<List<MesaRespuesta>> ObtenerMesasAsync(EstadoMesa? estado)
    {
        var consulta = _contexto.Mesa.AsNoTracking();

        if (estado.HasValue)
        {
            consulta = consulta.Where(mesa => mesa.Estado == estado.Value);
        }

        return await ProyectarRespuesta(consulta.OrderBy(mesa => mesa.NumeroMesa)).ToListAsync();
    }

    public async Task<List<MesaRespuesta>> ObtenerMesasDisponiblesAsync(int? capacidadMinima)
    {
        var consulta = _contexto.Mesa
            .AsNoTracking()
            .Where(mesa => mesa.EsActivo && mesa.Estado == EstadoMesa.Disponible);

        if (capacidadMinima.HasValue)
        {
            consulta = consulta.Where(mesa => mesa.Capacidad >= capacidadMinima.Value);
        }

        return await ProyectarRespuesta(consulta
                .OrderBy(mesa => mesa.Capacidad)
                .ThenBy(mesa => mesa.NumeroMesa))
            .ToListAsync();
    }

    public async Task<MesaRespuesta> ObtenerMesaPorIdAsync(int idMesa)
    {
        var mesa = await ProyectarRespuesta(_contexto.Mesa
                .AsNoTracking()
                .Where(registro => registro.IdMesa == idMesa))
            .FirstOrDefaultAsync();

        return mesa ?? throw new ExcepcionRecursoNoEncontrado("la mesa", idMesa);
    }

    public async Task<MesaRespuesta> RegistrarMesaAsync(CrearMesaSolicitud solicitud)
    {
        await ValidarNumeroDisponibleAsync(solicitud.NumeroMesa, idMesaActual: null);

        var mesa = new Mesa
        {
            NumeroMesa = solicitud.NumeroMesa,
            Capacidad = solicitud.Capacidad,
            Estado = EstadoMesa.Disponible,
            EsActivo = true,
            FechaCreacion = _proveedorTiempo.GetLocalNow().DateTime,
        };

        _contexto.Mesa.Add(mesa);
        await _contexto.SaveChangesAsync();
        return await ObtenerMesaPorIdAsync(mesa.IdMesa);
    }

    public async Task<MesaRespuesta> ActualizarMesaAsync(int idMesa, ActualizarMesaSolicitud solicitud)
    {
        var mesa = await ObtenerEntidadAsync(idMesa);
        await ValidarNumeroDisponibleAsync(solicitud.NumeroMesa, idMesa);

        mesa.NumeroMesa = solicitud.NumeroMesa;
        mesa.Capacidad = solicitud.Capacidad;

        await _contexto.SaveChangesAsync();
        return await ObtenerMesaPorIdAsync(idMesa);
    }

    public async Task<MesaRespuesta> CambiarEstadoMesaAsync(int idMesa, EstadoMesa estado)
    {
        var mesa = await ObtenerEntidadAsync(idMesa);

        if (mesa.Estado != estado)
        {
            var idPedidoActivo = await _contexto.Pedido
                .Where(pedido => pedido.IdMesa == idMesa
                    && (pedido.Estado == EstadoPedido.Pendiente || pedido.Estado == EstadoPedido.EnPreparacion))
                .Select(pedido => (int?)pedido.IdPedido)
                .FirstOrDefaultAsync();

            if (idPedidoActivo.HasValue && estado != EstadoMesa.Ocupada)
            {
                throw new ExcepcionConflicto(
                    $"La mesa {mesa.NumeroMesa} tiene el pedido #{idPedidoActivo} activo. Complete o cancele el pedido antes de cambiar el estado de la mesa.");
            }

            mesa.Estado = estado;
            mesa.EsActivo = estado != EstadoMesa.Inactiva;
            await _contexto.SaveChangesAsync();
        }

        return await ObtenerMesaPorIdAsync(idMesa);
    }

    private static IQueryable<MesaRespuesta> ProyectarRespuesta(IQueryable<Mesa> consulta) =>
        consulta.Select(mesa => new MesaRespuesta
        {
            IdMesa = mesa.IdMesa,
            NumeroMesa = mesa.NumeroMesa,
            Capacidad = mesa.Capacidad,
            Estado = mesa.Estado,
            EsActivo = mesa.EsActivo,
            FechaCreacion = mesa.FechaCreacion,
            IdPedidoActivo = mesa.ListaPedido
                .Where(pedido => pedido.Estado == EstadoPedido.Pendiente || pedido.Estado == EstadoPedido.EnPreparacion)
                .Select(pedido => (int?)pedido.IdPedido)
                .FirstOrDefault(),
        });

    private async Task<Mesa> ObtenerEntidadAsync(int idMesa) =>
        await _contexto.Mesa.FirstOrDefaultAsync(mesa => mesa.IdMesa == idMesa)
        ?? throw new ExcepcionRecursoNoEncontrado("la mesa", idMesa);

    private async Task ValidarNumeroDisponibleAsync(int numeroMesa, int? idMesaActual)
    {
        var existe = await _contexto.Mesa.AnyAsync(mesa =>
            mesa.NumeroMesa == numeroMesa
            && (idMesaActual == null || mesa.IdMesa != idMesaActual));

        if (existe)
        {
            throw new ExcepcionConflicto($"Ya existe una mesa con el número {numeroMesa}.");
        }
    }
}
