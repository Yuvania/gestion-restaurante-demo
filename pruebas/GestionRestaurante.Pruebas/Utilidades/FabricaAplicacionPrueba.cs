using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace GestionRestaurante.Pruebas.Utilidades;

/// <summary>
/// Levanta la API completa en memoria para las pruebas de integración, con una base
/// SQLite temporal propia (se aplican las migraciones y los datos iniciales reales).
/// </summary>
public class FabricaAplicacionPrueba : WebApplicationFactory<Program>
{
    private readonly string _rutaBaseDatos = Path.Combine(Path.GetTempPath(), $"restaurante-prueba-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder constructor)
    {
        constructor.UseEnvironment("Pruebas");
        constructor.ConfigureAppConfiguration((_, configuracion) =>
        {
            configuracion.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Restaurante"] = $"Data Source={_rutaBaseDatos}",
                ["BaseDatos:AplicarMigracionesAlIniciar"] = "true",
                ["BaseDatos:CargarDatosIniciales"] = "true",
            });
        });
    }

    protected override void Dispose(bool liberando)
    {
        base.Dispose(liberando);
        SqliteConnection.ClearAllPools();
        foreach (var archivo in new[] { _rutaBaseDatos, $"{_rutaBaseDatos}-wal", $"{_rutaBaseDatos}-shm" })
        {
            if (File.Exists(archivo))
            {
                File.Delete(archivo);
            }
        }
    }
}
