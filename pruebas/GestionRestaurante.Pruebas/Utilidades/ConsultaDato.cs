using GestionRestaurante.Datos;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Pruebas.Utilidades;

/// <summary>
/// Atajos para ubicar los registros de los datos iniciales por nombre o número.
/// </summary>
public static class ConsultaDato
{
    public static async Task<int> ObtenerIdProductoAsync(ContextoRestaurante contexto, string nombre) =>
        (await contexto.Producto.SingleAsync(producto => producto.Nombre == nombre)).IdProducto;

    public static async Task<int> ObtenerIdMesaAsync(ContextoRestaurante contexto, int numeroMesa) =>
        (await contexto.Mesa.SingleAsync(mesa => mesa.NumeroMesa == numeroMesa)).IdMesa;
}
