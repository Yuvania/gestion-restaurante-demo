namespace GestionRestaurante.Pruebas.Utilidades;

/// <summary>
/// Reloj fijo para que las pruebas no dependan de la fecha en que se ejecutan.
/// La zona horaria es UTC, así que la hora local es igual a la hora indicada.
/// </summary>
public class ProveedorTiempoFijo : TimeProvider
{
    public static readonly DateTime FechaPorDefecto = new(2026, 6, 15, 14, 0, 0);

    private readonly DateTimeOffset _ahora;

    public ProveedorTiempoFijo()
        : this(FechaPorDefecto)
    {
    }

    public ProveedorTiempoFijo(DateTime ahora)
    {
        _ahora = new DateTimeOffset(ahora, TimeSpan.Zero);
    }

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => _ahora;
}
