using GestionRestaurante.Entidades;
using GestionRestaurante.Enumeraciones;
using GestionRestaurante.Servicios;
using GestionRestaurante.Validaciones;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Datos;

/// <summary>
/// Datos ficticios para probar la aplicación: 5 categorías, 20 productos, 10 clientes,
/// 8 mesas y 15 pedidos con detalles en distintos estados.
/// Solo se cargan si la base está vacía, por lo que no se duplican al reiniciar.
/// Los precios se escriben en colones y se guardan en céntimos (× 100).
/// </summary>
public static class DatosIniciales
{
    private const int CentimoPorColon = 100;

    private sealed record DefinicionProducto(string Categoria, string Nombre, string Descripcion, int PrecioColon, bool EsActivo = true);

    private sealed record DefinicionLinea(int NumeroProducto, int Cantidad, int? PrecioHistoricoColon = null, string? Observaciones = null);

    private sealed record DefinicionPedido(
        double HorasAtras,
        EstadoPedido Estado,
        int? NumeroCliente,
        int? NumeroMesa,
        string? Observaciones,
        DefinicionLinea[] ListaLinea);

    private static readonly (string Nombre, string Descripcion)[] ListaCategoria =
    {
        ("Entradas", "Bocas y platos para compartir"),
        ("Platos fuertes", "Platos principales de la casa"),
        ("Comida típica", "Platos tradicionales costarricenses"),
        ("Bebidas", "Bebidas frías y calientes"),
        ("Postres", "Postres caseros"),
    };

    private static readonly DefinicionProducto[] ListaProducto =
    {
        new("Entradas", "Patacones con frijolito", "Patacones con frijoles molidos y pico de gallo", 3200),
        new("Entradas", "Ceviche de corvina", "Corvina marinada en limón con culantro", 4800),
        new("Entradas", "Nachos de la casa", "Nachos con frijoles, queso y guacamole", 4500),
        new("Entradas", "Sopa negra", "Sopa de frijoles negros con huevo duro", 3500),
        new("Platos fuertes", "Lomito en salsa de hongos", "Lomito de res con salsa de hongos y papas", 9800),
        new("Platos fuertes", "Filete de pescado al ajillo", "Filete de pescado con arroz y ensalada", 8500),
        new("Platos fuertes", "Pollo a la plancha", "Pechuga a la plancha con vegetales", 6900),
        new("Platos fuertes", "Pasta alfredo con camarones", "Fettuccine en salsa alfredo con camarones", 8900),
        new("Comida típica", "Casado con bistec", "Arroz, frijoles, ensalada, plátano maduro y bistec", 5500),
        new("Comida típica", "Casado con pollo", "Arroz, frijoles, ensalada, plátano maduro y pollo", 5200),
        new("Comida típica", "Gallo pinto con huevo", "Gallo pinto, huevo, natilla y tortilla", 3800),
        new("Comida típica", "Arroz con pollo", "Arroz con pollo, papas tostadas y ensalada", 4900),
        new("Bebidas", "Fresco natural de cas", "Fresco natural en agua o en leche", 1500),
        new("Bebidas", "Café chorreado", "Café costarricense chorreado", 1200),
        new("Bebidas", "Agua de sapo", "Bebida de tapa de dulce, limón y jengibre", 1600),
        new("Bebidas", "Refresco gaseoso", "Refresco en lata", 1300),
        new("Postres", "Tres leches", "Queque tres leches de la casa", 2500),
        new("Postres", "Arroz con leche", "Arroz con leche y canela", 1800),
        new("Postres", "Flan de coco", "Flan casero de coco", 2200),
        new("Postres", "Queque seco", "Tajada de queque seco (temporada)", 1500, EsActivo: false),
    };

    private static readonly (string Nombre, string PrimerApellido, string SegundoApellido, string Telefono)[] ListaCliente =
    {
        ("Ana", "Mora", "Solís", "88001001"),
        ("Carlos", "Jiménez", "Rojas", "88001002"),
        ("María", "Vargas", "Castro", "88001003"),
        ("José", "Rodríguez", "Araya", "88001004"),
        ("Laura", "Chaves", "Quesada", "88001005"),
        ("Diego", "Alvarado", "Brenes", "88001006"),
        ("Sofía", "Salazar", "Campos", "88001007"),
        ("Andrés", "Herrera", "Ulate", "88001008"),
        ("Valeria", "Núñez", "Porras", "88001009"),
        ("Esteban", "Murillo", "Venegas", "88001010"),
    };

    private static readonly (int NumeroMesa, int Capacidad)[] ListaMesa =
    {
        (1, 2), (2, 2), (3, 4), (4, 4), (5, 4), (6, 6), (7, 6), (8, 8),
    };

    /// <summary>Número de mesa que se carga como Inactiva para probar ese estado.</summary>
    private const int NumeroMesaInactiva = 8;

    private static readonly DefinicionPedido[] ListaPedido =
    {
        new(150, EstadoPedido.Completado, 1, 1, null, new[] { new DefinicionLinea(9, 2, PrecioHistoricoColon: 5200), new DefinicionLinea(13, 2) }),
        new(140, EstadoPedido.Completado, 2, null, "Para llevar", new[] { new DefinicionLinea(12, 1), new DefinicionLinea(16, 1) }),
        new(118, EstadoPedido.Completado, 3, 3, null, new[] { new DefinicionLinea(5, 2), new DefinicionLinea(2, 1), new DefinicionLinea(14, 2), new DefinicionLinea(17, 2) }),
        new(100, EstadoPedido.Cancelado, null, 2, "El cliente se retiró antes de recibir el pedido", new[] { new DefinicionLinea(3, 1) }),
        new(96, EstadoPedido.Completado, 4, 5, null, new[] { new DefinicionLinea(8, 1), new DefinicionLinea(6, 1), new DefinicionLinea(15, 2) }),
        new(72, EstadoPedido.Completado, 5, 6, "Celebración de cumpleaños", new[] { new DefinicionLinea(10, 3), new DefinicionLinea(11, 1), new DefinicionLinea(13, 4, Observaciones: "Dos en leche"), new DefinicionLinea(19, 2) }),
        new(50, EstadoPedido.Completado, 6, null, "Para llevar", new[] { new DefinicionLinea(1, 2), new DefinicionLinea(4, 1), new DefinicionLinea(20, 1) }),
        new(30, EstadoPedido.Completado, null, 4, null, new[] { new DefinicionLinea(7, 2), new DefinicionLinea(16, 2) }),
        new(26, EstadoPedido.Cancelado, 7, null, "Pedido duplicado", new[] { new DefinicionLinea(5, 1) }),
        new(5, EstadoPedido.Completado, 8, 1, null, new[] { new DefinicionLinea(9, 1), new DefinicionLinea(14, 1), new DefinicionLinea(18, 1) }),
        new(3, EstadoPedido.Completado, null, 2, null, new[] { new DefinicionLinea(2, 2), new DefinicionLinea(15, 2) }),
        new(2, EstadoPedido.Completado, 9, null, "Para llevar", new[] { new DefinicionLinea(11, 2), new DefinicionLinea(14, 2) }),
        new(0.7, EstadoPedido.EnPreparacion, 10, 3, null, new[] { new DefinicionLinea(6, 2, Observaciones: "Uno sin ajo"), new DefinicionLinea(13, 2) }),
        new(0.4, EstadoPedido.Pendiente, null, 5, null, new[] { new DefinicionLinea(3, 1), new DefinicionLinea(16, 3) }),
        new(0.15, EstadoPedido.Pendiente, 1, 6, "Mesa junto a la ventana", new[] { new DefinicionLinea(8, 1), new DefinicionLinea(17, 1) }),
    };

    /// <summary>
    /// Carga los datos si la base no tiene categorías ni pedidos.
    /// Devuelve verdadero si cargó datos y falso si la base ya tenía información.
    /// </summary>
    public static async Task<bool> CargarAsync(ContextoRestaurante contexto, TimeProvider proveedorTiempo)
    {
        var yaTieneDato = await contexto.Categoria.AnyAsync() || await contexto.Pedido.AnyAsync();
        if (yaTieneDato)
        {
            return false;
        }

        var ahora = proveedorTiempo.GetLocalNow().DateTime;
        var fechaAlta = ahora.AddDays(-30);

        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        var diccionarioCategoria = ListaCategoria
            .Select(definicion => new Categoria
            {
                Nombre = definicion.Nombre,
                Descripcion = definicion.Descripcion,
                EsActivo = true,
                FechaCreacion = fechaAlta,
            })
            .ToDictionary(categoria => categoria.Nombre);
        contexto.Categoria.AddRange(diccionarioCategoria.Values);

        var listaProducto = ListaProducto
            .Select(definicion => new Producto
            {
                Categoria = diccionarioCategoria[definicion.Categoria],
                Nombre = definicion.Nombre,
                Descripcion = definicion.Descripcion,
                Precio = definicion.PrecioColon * CentimoPorColon,
                EsActivo = definicion.EsActivo,
                FechaCreacion = fechaAlta,
            })
            .ToList();
        contexto.Producto.AddRange(listaProducto);

        var listaCliente = ListaCliente
            .Select((definicion, indice) => new Cliente
            {
                Nombre = definicion.Nombre,
                PrimerApellido = definicion.PrimerApellido,
                SegundoApellido = definicion.SegundoApellido,
                Telefono = definicion.Telefono,
                CorreoElectronico = $"cliente{indice + 1:00}@correo.test",
                EsActivo = true,
                FechaCreacion = fechaAlta,
            })
            .ToList();
        contexto.Cliente.AddRange(listaCliente);

        var diccionarioMesa = ListaMesa
            .Select(definicion => new Mesa
            {
                NumeroMesa = definicion.NumeroMesa,
                Capacidad = definicion.Capacidad,
                Estado = definicion.NumeroMesa == NumeroMesaInactiva ? EstadoMesa.Inactiva : EstadoMesa.Disponible,
                EsActivo = definicion.NumeroMesa != NumeroMesaInactiva,
                FechaCreacion = fechaAlta,
            })
            .ToDictionary(mesa => mesa.NumeroMesa);
        contexto.Mesa.AddRange(diccionarioMesa.Values);

        foreach (var definicion in ListaPedido)
        {
            var fechaPedido = ahora.AddHours(-definicion.HorasAtras);
            var pedido = new Pedido
            {
                FechaPedido = fechaPedido,
                Estado = definicion.Estado,
                Observaciones = definicion.Observaciones,
                Cliente = definicion.NumeroCliente is int numeroCliente ? listaCliente[numeroCliente - 1] : null,
                Mesa = definicion.NumeroMesa is int numeroMesa ? diccionarioMesa[numeroMesa] : null,
                FechaModificacion = definicion.Estado is EstadoPedido.Completado or EstadoPedido.Cancelado
                    ? fechaPedido.AddMinutes(45)
                    : null,
            };

            foreach (var linea in definicion.ListaLinea)
            {
                var producto = listaProducto[linea.NumeroProducto - 1];
                var precioUnitario = linea.PrecioHistoricoColon is int precioHistorico
                    ? precioHistorico * CentimoPorColon
                    : producto.Precio;

                pedido.ListaDetallePedido.Add(new DetallePedido
                {
                    Producto = producto,
                    Cantidad = linea.Cantidad,
                    PrecioUnitario = precioUnitario,
                    Subtotal = CalculadoraPedido.CalcularSubtotal(linea.Cantidad, precioUnitario),
                    Observaciones = linea.Observaciones,
                });
            }

            pedido.Total = CalculadoraPedido.CalcularTotalPedido(pedido.ListaDetallePedido);

            // Una mesa con un pedido activo queda ocupada.
            if (pedido.Mesa is not null && ReglaEstadoPedido.EsActivo(pedido.Estado))
            {
                pedido.Mesa.Estado = EstadoMesa.Ocupada;
            }

            contexto.Pedido.Add(pedido);
        }

        await contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
        return true;
    }
}
