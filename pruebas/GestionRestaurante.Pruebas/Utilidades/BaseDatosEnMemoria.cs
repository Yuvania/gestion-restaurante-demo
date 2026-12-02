using GestionRestaurante.Datos;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Pruebas.Utilidades;

/// <summary>
/// Base SQLite en memoria creada con las migraciones reales del proyecto.
/// La conexión se mantiene abierta mientras dure la prueba.
/// </summary>
public sealed class BaseDatosEnMemoria : IDisposable
{
    private readonly SqliteConnection _conexion;

    public ProveedorTiempoFijo ProveedorTiempo { get; } = new();

    public BaseDatosEnMemoria(bool cargarDatoInicial = true)
    {
        _conexion = new SqliteConnection("Data Source=:memory:");
        _conexion.Open();

        using var contexto = CrearContexto();
        contexto.Database.Migrate();

        if (cargarDatoInicial)
        {
            DatosIniciales.CargarAsync(contexto, ProveedorTiempo).GetAwaiter().GetResult();
        }
    }

    public ContextoRestaurante CrearContexto()
    {
        var opciones = new DbContextOptionsBuilder<ContextoRestaurante>()
            .UseSqlite(_conexion)
            .Options;
        return new ContextoRestaurante(opciones);
    }

    public void Dispose() => _conexion.Dispose();
}
