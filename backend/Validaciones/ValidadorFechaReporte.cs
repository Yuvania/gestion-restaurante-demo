using GestionRestaurante.Excepciones;

namespace GestionRestaurante.Validaciones;

/// <summary>
/// Valida el rango de fechas de los reportes y lo convierte a un intervalo de fecha y hora
/// [inicio del primer día, inicio del día siguiente al último).
/// </summary>
public static class ValidadorFechaReporte
{
    public static (DateTime Desde, DateTime Hasta) ObtenerIntervalo(DateOnly fechaInicio, DateOnly fechaFin)
    {
        if (fechaFin < fechaInicio)
        {
            throw new ExcepcionNegocio("La fecha final no puede ser anterior a la fecha inicial.");
        }

        var cantidadDia = fechaFin.DayNumber - fechaInicio.DayNumber + 1;
        if (cantidadDia > ReglaNegocio.DiaMaximoReporte)
        {
            throw new ExcepcionNegocio($"El rango de fechas no puede superar {ReglaNegocio.DiaMaximoReporte} días.");
        }

        var desde = fechaInicio.ToDateTime(TimeOnly.MinValue);
        var hasta = fechaFin.AddDays(1).ToDateTime(TimeOnly.MinValue);
        return (desde, hasta);
    }
}
