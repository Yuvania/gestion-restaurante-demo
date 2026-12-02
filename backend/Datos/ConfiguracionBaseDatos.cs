using Microsoft.Data.Sqlite;

namespace GestionRestaurante.Datos;

/// <summary>
/// Resuelve la cadena de conexión de SQLite. Si la ruta del archivo es relativa
/// (por ejemplo "restaurante.db"), se ubica dentro de la carpeta del proyecto backend,
/// de modo que no depende de rutas absolutas de cada computadora.
/// </summary>
public static class ConfiguracionBaseDatos
{
    public const string NombreCadenaConexion = "Restaurante";

    public const string CadenaConexionPorDefecto = "Data Source=restaurante.db";

    public static string ObtenerCadenaConexion(IConfiguration configuracion, string rutaContenido)
    {
        var cadenaConfigurada = configuracion.GetConnectionString(NombreCadenaConexion);
        if (string.IsNullOrWhiteSpace(cadenaConfigurada))
        {
            cadenaConfigurada = CadenaConexionPorDefecto;
        }

        var constructorCadena = new SqliteConnectionStringBuilder(cadenaConfigurada);
        var esMemoria = constructorCadena.DataSource == ":memory:"
            || constructorCadena.Mode == SqliteOpenMode.Memory;

        if (!esMemoria && !Path.IsPathRooted(constructorCadena.DataSource))
        {
            constructorCadena.DataSource = Path.Combine(rutaContenido, constructorCadena.DataSource);
        }

        return constructorCadena.ToString();
    }
}
