using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Datos;

/// <summary>
/// Aplica las migraciones pendientes al iniciar la aplicación y carga los datos iniciales
/// de prueba solo si la base está vacía.
/// </summary>
public static class InicializadorBaseDatos
{
    public static async Task InicializarAsync(IServiceProvider proveedorServicio)
    {
        using var alcance = proveedorServicio.CreateScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<ContextoRestaurante>();
        var configuracion = alcance.ServiceProvider.GetRequiredService<IConfiguration>();
        var proveedorTiempo = alcance.ServiceProvider.GetRequiredService<TimeProvider>();
        var registro = alcance.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(InicializadorBaseDatos));

        var aplicarMigracion = configuracion.GetValue("BaseDatos:AplicarMigracionesAlIniciar", true);
        if (aplicarMigracion)
        {
            registro.LogInformation("Aplicando migraciones pendientes de la base de datos.");
            await contexto.Database.MigrateAsync();
        }

        var cargarDato = configuracion.GetValue("BaseDatos:CargarDatosIniciales", true);
        if (cargarDato)
        {
            var seCargo = await DatosIniciales.CargarAsync(contexto, proveedorTiempo);
            registro.LogInformation(seCargo
                ? "Se cargaron los datos iniciales de prueba."
                : "La base ya tenía datos; no se cargaron datos iniciales.");
        }
    }
}
