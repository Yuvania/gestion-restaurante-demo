using GestionRestaurante.Datos;
using GestionRestaurante.DTOs;
using GestionRestaurante.Entidades;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Excepciones;
using GestionRestaurante.Interfaces;
using GestionRestaurante.Validaciones;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Servicios;

/// <summary>
/// Módulo de pedidos: registrar, agregar y quitar productos, modificar cantidades,
/// cambiar estados, cancelar y consultar el historial. Los importes se calculan aquí,
/// nunca en el frontend, y todas las operaciones que modifican datos usan transacción.
/// </summary>
public class PedidoServicio : IPedidoServicio
{
    private readonly ContextoRestaurante _contexto;
    private readonly TimeProvider _proveedorTiempo;

    public PedidoServicio(ContextoRestaurante contexto, TimeProvider proveedorTiempo)
    {
        _contexto = contexto;
        _proveedorTiempo = proveedorTiempo;
    }

    public async Task<List<PedidoResumenRespuesta>> ObtenerPedidosAsync(FiltroPedidoSolicitud filtro)
    {
        var consulta = _contexto.Pedido.AsNoTracking();

        if (filtro.Estado.HasValue)
        {
            consulta = consulta.Where(pedido => pedido.Estado == filtro.Estado.Value);
        }

        if (filtro.FechaInicio.HasValue && filtro.FechaFin.HasValue && filtro.FechaFin < filtro.FechaInicio)
        {
            throw new ExcepcionNegocio("La fecha final no puede ser anterior a la fecha inicial.");
        }

        if (filtro.FechaInicio.HasValue)
        {
            var desde = filtro.FechaInicio.Value.ToDateTime(TimeOnly.MinValue);
            consulta = consulta.Where(pedido => pedido.FechaPedido >= desde);
        }

        if (filtro.FechaFin.HasValue)
        {
            var hasta = filtro.FechaFin.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            consulta = consulta.Where(pedido => pedido.FechaPedido < hasta);
        }

        if (filtro.IdCliente.HasValue)
        {
            consulta = consulta.Where(pedido => pedido.IdCliente == filtro.IdCliente.Value);
        }

        if (filtro.IdMesa.HasValue)
        {
            consulta = consulta.Where(pedido => pedido.IdMesa == filtro.IdMesa.Value);
        }

        return await consulta
            .OrderByDescending(pedido => pedido.FechaPedido)
            .ThenByDescending(pedido => pedido.IdPedido)
            .Select(pedido => new PedidoResumenRespuesta
            {
                IdPedido = pedido.IdPedido,
                IdCliente = pedido.IdCliente,
                NombreCliente = pedido.Cliente == null
                    ? null
                    : UtilidadTexto.ConstruirNombreCompleto(pedido.Cliente.Nombre, pedido.Cliente.PrimerApellido, pedido.Cliente.SegundoApellido),
                IdMesa = pedido.IdMesa,
                NumeroMesa = pedido.Mesa == null ? null : (int?)pedido.Mesa.NumeroMesa,
                FechaPedido = pedido.FechaPedido,
                Estado = pedido.Estado,
                Total = pedido.Total,
                Observaciones = pedido.Observaciones,
                FechaModificacion = pedido.FechaModificacion,
                CantidadProducto = pedido.ListaDetallePedido.Sum(detalle => detalle.Cantidad),
            })
            .ToListAsync();
    }

    public async Task<PedidoRespuesta> ObtenerPedidoPorIdAsync(int idPedido)
    {
        var pedido = await _contexto.Pedido
            .AsNoTracking()
            .Include(registro => registro.Cliente)
            .Include(registro => registro.Mesa)
            .Include(registro => registro.ListaDetallePedido)
                .ThenInclude(detalle => detalle.Producto)
            .FirstOrDefaultAsync(registro => registro.IdPedido == idPedido)
            ?? throw new ExcepcionRecursoNoEncontrado("el pedido", idPedido);

        return ConvertirARespuesta(pedido);
    }

    public async Task<PedidoRespuesta> RegistrarPedidoAsync(CrearPedidoSolicitud solicitud)
    {
        if (solicitud.ListaDetalle is null || solicitud.ListaDetalle.Count == 0)
        {
            throw new ExcepcionNegocio("El pedido debe incluir al menos un producto.");
        }

        await using var transaccion = await _contexto.Database.BeginTransactionAsync();

        var pedido = new Pedido
        {
            FechaPedido = ObtenerAhora(),
            Estado = EstadoPedido.Pendiente,
            Observaciones = UtilidadTexto.NormalizarOpcional(solicitud.Observaciones),
        };

        if (solicitud.IdCliente is int idCliente)
        {
            pedido.Cliente = await ObtenerClienteValidoAsync(idCliente);
        }

        if (solicitud.IdMesa is int idMesa)
        {
            var mesa = await ObtenerMesaParaPedidoAsync(idMesa);
            mesa.Estado = EstadoMesa.Ocupada;
            pedido.Mesa = mesa;
        }

        var diccionarioProducto = await ObtenerProductosValidosAsync(solicitud.ListaDetalle.Select(linea => linea.IdProducto));
        foreach (var linea in solicitud.ListaDetalle)
        {
            pedido.ListaDetallePedido.Add(CrearDetalle(diccionarioProducto[linea.IdProducto], linea.Cantidad, linea.Observaciones));
        }

        pedido.Total = CalculadoraPedido.CalcularTotalPedido(pedido.ListaDetallePedido);

        _contexto.Pedido.Add(pedido);
        await _contexto.SaveChangesAsync();
        await transaccion.CommitAsync();

        return await ObtenerPedidoPorIdAsync(pedido.IdPedido);
    }

    public async Task<PedidoRespuesta> ActualizarPedidoAsync(int idPedido, ActualizarPedidoSolicitud solicitud)
    {
        await using var transaccion = await _contexto.Database.BeginTransactionAsync();
        var pedido = await ObtenerPedidoModificableAsync(idPedido);

        if (solicitud.IdCliente != pedido.IdCliente)
        {
            pedido.Cliente = solicitud.IdCliente is int idCliente
                ? await ObtenerClienteValidoAsync(idCliente)
                : null;
            pedido.IdCliente = solicitud.IdCliente;
        }

        pedido.Observaciones = UtilidadTexto.NormalizarOpcional(solicitud.Observaciones);
        pedido.FechaModificacion = ObtenerAhora();

        await _contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
        return await ObtenerPedidoPorIdAsync(idPedido);
    }

    public async Task<PedidoRespuesta> AgregarDetalleAsync(int idPedido, AgregarDetallePedidoSolicitud solicitud)
    {
        await using var transaccion = await _contexto.Database.BeginTransactionAsync();
        var pedido = await ObtenerPedidoModificableAsync(idPedido);
        var diccionarioProducto = await ObtenerProductosValidosAsync(new[] { solicitud.IdProducto });
        var producto = diccionarioProducto[solicitud.IdProducto];
        var observaciones = UtilidadTexto.NormalizarOpcional(solicitud.Observaciones);

        // Si el producto ya está en el pedido con las mismas observaciones, se suma la cantidad
        // a esa línea y se conserva su precio unitario original.
        var detalleExistente = pedido.ListaDetallePedido.FirstOrDefault(detalle =>
            detalle.IdProducto == producto.IdProducto && detalle.Observaciones == observaciones);

        if (detalleExistente is not null)
        {
            var cantidadNueva = detalleExistente.Cantidad + solicitud.Cantidad;
            ValidarCantidad(cantidadNueva);
            detalleExistente.Cantidad = cantidadNueva;
            detalleExistente.Subtotal = CalculadoraPedido.CalcularSubtotal(cantidadNueva, detalleExistente.PrecioUnitario);
        }
        else
        {
            pedido.ListaDetallePedido.Add(CrearDetalle(producto, solicitud.Cantidad, observaciones));
        }

        pedido.Total = CalculadoraPedido.CalcularTotalPedido(pedido.ListaDetallePedido);
        pedido.FechaModificacion = ObtenerAhora();

        await _contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
        return await ObtenerPedidoPorIdAsync(idPedido);
    }

    public async Task<PedidoRespuesta> ActualizarDetalleAsync(int idPedido, int idDetallePedido, ActualizarDetallePedidoSolicitud solicitud)
    {
        ValidarCantidad(solicitud.Cantidad);

        await using var transaccion = await _contexto.Database.BeginTransactionAsync();
        var pedido = await ObtenerPedidoModificableAsync(idPedido);
        var detalle = ObtenerDetalle(pedido, idDetallePedido);

        detalle.Cantidad = solicitud.Cantidad;
        detalle.Observaciones = UtilidadTexto.NormalizarOpcional(solicitud.Observaciones);
        // El subtotal usa el precio unitario guardado en la línea, no el precio actual del producto.
        detalle.Subtotal = CalculadoraPedido.CalcularSubtotal(detalle.Cantidad, detalle.PrecioUnitario);

        pedido.Total = CalculadoraPedido.CalcularTotalPedido(pedido.ListaDetallePedido);
        pedido.FechaModificacion = ObtenerAhora();

        await _contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
        return await ObtenerPedidoPorIdAsync(idPedido);
    }

    public async Task<PedidoRespuesta> EliminarDetalleAsync(int idPedido, int idDetallePedido)
    {
        await using var transaccion = await _contexto.Database.BeginTransactionAsync();
        var pedido = await ObtenerPedidoModificableAsync(idPedido);

        if (!ReglaEstadoPedido.PermiteEliminarDetalle(pedido.Estado))
        {
            throw new ExcepcionNegocio("Solo se pueden eliminar productos de pedidos en estado Pendiente.");
        }

        var detalle = ObtenerDetalle(pedido, idDetallePedido);
        if (pedido.ListaDetallePedido.Count == 1)
        {
            throw new ExcepcionNegocio("El pedido debe conservar al menos un producto. Si desea anularlo, cancele el pedido.");
        }

        pedido.ListaDetallePedido.Remove(detalle);
        _contexto.DetallePedido.Remove(detalle);

        pedido.Total = CalculadoraPedido.CalcularTotalPedido(pedido.ListaDetallePedido);
        pedido.FechaModificacion = ObtenerAhora();

        await _contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
        return await ObtenerPedidoPorIdAsync(idPedido);
    }

    public async Task<PedidoRespuesta> CambiarEstadoPedidoAsync(int idPedido, EstadoPedido estadoNuevo)
    {
        await using var transaccion = await _contexto.Database.BeginTransactionAsync();

        var pedido = await _contexto.Pedido
            .Include(registro => registro.Mesa)
            .Include(registro => registro.ListaDetallePedido)
            .FirstOrDefaultAsync(registro => registro.IdPedido == idPedido)
            ?? throw new ExcepcionRecursoNoEncontrado("el pedido", idPedido);

        if (pedido.Estado == estadoNuevo)
        {
            throw new ExcepcionNegocio($"El pedido #{idPedido} ya está en estado {DescribirEstado(estadoNuevo)}.");
        }

        if (!ReglaEstadoPedido.EsTransicionValida(pedido.Estado, estadoNuevo))
        {
            throw new ExcepcionNegocio(
                $"No se puede cambiar el pedido #{idPedido} de {DescribirEstado(pedido.Estado)} a {DescribirEstado(estadoNuevo)}.");
        }

        if (estadoNuevo == EstadoPedido.Completado && pedido.ListaDetallePedido.Count == 0)
        {
            throw new ExcepcionNegocio("No se puede completar un pedido sin productos.");
        }

        pedido.Estado = estadoNuevo;
        pedido.FechaModificacion = ObtenerAhora();

        // Al completar o cancelar, la mesa queda disponible.
        if (ReglaEstadoPedido.LiberaMesa(estadoNuevo) && pedido.Mesa is not null && pedido.Mesa.Estado == EstadoMesa.Ocupada)
        {
            pedido.Mesa.Estado = EstadoMesa.Disponible;
            pedido.Mesa.EsActivo = true;
        }

        await _contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
        return await ObtenerPedidoPorIdAsync(idPedido);
    }

    /// <summary>Nombre legible de un estado para los mensajes.</summary>
    public static string DescribirEstado(EstadoPedido estado) => estado switch
    {
        EstadoPedido.Pendiente => "Pendiente",
        EstadoPedido.EnPreparacion => "En preparación",
        EstadoPedido.Completado => "Completado",
        EstadoPedido.Cancelado => "Cancelado",
        _ => estado.ToString(),
    };

    private DateTime ObtenerAhora() => _proveedorTiempo.GetLocalNow().DateTime;

    private static void ValidarCantidad(int cantidad)
    {
        if (cantidad < ReglaNegocio.CantidadMinima)
        {
            throw new ExcepcionNegocio("La cantidad debe ser mayor que cero.");
        }

        if (cantidad > ReglaNegocio.CantidadMaxima)
        {
            throw new ExcepcionNegocio($"La cantidad de un producto no puede superar {ReglaNegocio.CantidadMaxima}.");
        }
    }

    private static DetallePedido CrearDetalle(Producto producto, int cantidad, string? observaciones)
    {
        ValidarCantidad(cantidad);

        // Se copia el precio actual del producto: el detalle lo conserva aunque el precio cambie después.
        return new DetallePedido
        {
            IdProducto = producto.IdProducto,
            Producto = producto,
            Cantidad = cantidad,
            PrecioUnitario = producto.Precio,
            Subtotal = CalculadoraPedido.CalcularSubtotal(cantidad, producto.Precio),
            Observaciones = UtilidadTexto.NormalizarOpcional(observaciones),
        };
    }

    private static DetallePedido ObtenerDetalle(Pedido pedido, int idDetallePedido) =>
        pedido.ListaDetallePedido.FirstOrDefault(detalle => detalle.IdDetallePedido == idDetallePedido)
        ?? throw new ExcepcionRecursoNoEncontrado($"el producto en el pedido #{pedido.IdPedido}", idDetallePedido);

    private async Task<Pedido> ObtenerPedidoModificableAsync(int idPedido)
    {
        var pedido = await _contexto.Pedido
            .Include(registro => registro.ListaDetallePedido)
            .FirstOrDefaultAsync(registro => registro.IdPedido == idPedido)
            ?? throw new ExcepcionRecursoNoEncontrado("el pedido", idPedido);

        if (!ReglaEstadoPedido.PermiteModificar(pedido.Estado))
        {
            throw new ExcepcionNegocio(
                $"El pedido #{idPedido} está {DescribirEstado(pedido.Estado)} y ya no se puede modificar.");
        }

        return pedido;
    }

    private async Task<Cliente> ObtenerClienteValidoAsync(int idCliente)
    {
        var cliente = await _contexto.Cliente.FirstOrDefaultAsync(registro => registro.IdCliente == idCliente)
            ?? throw new ExcepcionNegocio($"El cliente con identificador {idCliente} no existe.");

        if (!cliente.EsActivo)
        {
            throw new ExcepcionNegocio($"El cliente «{cliente.Nombre}» está inactivo y no se puede asociar a un pedido.");
        }

        return cliente;
    }

    private async Task<Mesa> ObtenerMesaParaPedidoAsync(int idMesa)
    {
        var mesa = await _contexto.Mesa.FirstOrDefaultAsync(registro => registro.IdMesa == idMesa)
            ?? throw new ExcepcionNegocio($"La mesa con identificador {idMesa} no existe.");

        if (!mesa.EsActivo || mesa.Estado == EstadoMesa.Inactiva)
        {
            throw new ExcepcionNegocio($"La mesa {mesa.NumeroMesa} está inactiva y no puede recibir pedidos.");
        }

        // Una mesa no puede tener más de un pedido activo simultáneamente.
        var idPedidoActivo = await _contexto.Pedido
            .Where(pedido => pedido.IdMesa == idMesa
                && (pedido.Estado == EstadoPedido.Pendiente || pedido.Estado == EstadoPedido.EnPreparacion))
            .Select(pedido => (int?)pedido.IdPedido)
            .FirstOrDefaultAsync();

        if (idPedidoActivo.HasValue)
        {
            throw new ExcepcionConflicto(
                $"La mesa {mesa.NumeroMesa} ya tiene el pedido #{idPedidoActivo} activo. Una mesa no puede tener más de un pedido activo.");
        }

        return mesa;
    }

    /// <summary>
    /// Carga los productos solicitados y valida que existan, estén activos y que su categoría esté activa.
    /// </summary>
    private async Task<Dictionary<int, Producto>> ObtenerProductosValidosAsync(IEnumerable<int> listaIdProducto)
    {
        var listaIdDistinto = listaIdProducto.Distinct().ToList();
        var diccionarioProducto = await _contexto.Producto
            .Include(producto => producto.Categoria)
            .Where(producto => listaIdDistinto.Contains(producto.IdProducto))
            .ToDictionaryAsync(producto => producto.IdProducto);

        foreach (var idProducto in listaIdDistinto)
        {
            if (!diccionarioProducto.TryGetValue(idProducto, out var producto))
            {
                throw new ExcepcionNegocio($"El producto con identificador {idProducto} no existe.");
            }

            if (!producto.EsActivo)
            {
                throw new ExcepcionNegocio($"El producto «{producto.Nombre}» está inactivo y no se puede agregar al pedido.");
            }

            if (!producto.Categoria.EsActivo)
            {
                throw new ExcepcionNegocio(
                    $"El producto «{producto.Nombre}» pertenece a la categoría inactiva «{producto.Categoria.Nombre}» y no se puede agregar al pedido.");
            }
        }

        return diccionarioProducto;
    }

    private static PedidoRespuesta ConvertirARespuesta(Pedido pedido) => new()
    {
        IdPedido = pedido.IdPedido,
        IdCliente = pedido.IdCliente,
        NombreCliente = pedido.Cliente is null
            ? null
            : UtilidadTexto.ConstruirNombreCompleto(pedido.Cliente.Nombre, pedido.Cliente.PrimerApellido, pedido.Cliente.SegundoApellido),
        IdMesa = pedido.IdMesa,
        NumeroMesa = pedido.Mesa?.NumeroMesa,
        FechaPedido = pedido.FechaPedido,
        Estado = pedido.Estado,
        Total = pedido.Total,
        Observaciones = pedido.Observaciones,
        FechaModificacion = pedido.FechaModificacion,
        CantidadProducto = pedido.ListaDetallePedido.Sum(detalle => detalle.Cantidad),
        ListaDetalle = pedido.ListaDetallePedido
            .OrderBy(detalle => detalle.IdDetallePedido)
            .Select(detalle => new DetallePedidoRespuesta
            {
                IdDetallePedido = detalle.IdDetallePedido,
                IdProducto = detalle.IdProducto,
                NombreProducto = detalle.Producto.Nombre,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                Subtotal = detalle.Subtotal,
                Observaciones = detalle.Observaciones,
            })
            .ToList(),
        ListaEstadoSiguiente = ReglaEstadoPedido.ObtenerEstadoSiguiente(pedido.Estado).ToList(),
        PermiteModificar = ReglaEstadoPedido.PermiteModificar(pedido.Estado),
        PermiteEliminarDetalle = ReglaEstadoPedido.PermiteEliminarDetalle(pedido.Estado),
    };
}
