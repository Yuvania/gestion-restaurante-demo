namespace GestionRestaurante.Servicios;

/// <summary>
/// Utilidades para limpiar los textos que llegan en las solicitudes.
/// </summary>
public static class UtilidadTexto
{
    /// <summary>Quita espacios al inicio y al final; devuelve null si queda vacío.</summary>
    public static string? NormalizarOpcional(string? texto)
    {
        var textoLimpio = texto?.Trim();
        return string.IsNullOrEmpty(textoLimpio) ? null : textoLimpio;
    }

    /// <summary>Quita espacios al inicio y al final de un texto obligatorio.</summary>
    public static string NormalizarObligatorio(string texto) => texto.Trim();

    /// <summary>Une nombre y apellidos omitiendo los vacíos.</summary>
    public static string ConstruirNombreCompleto(string nombre, string? primerApellido, string? segundoApellido) =>
        string.Join(" ", new[] { nombre, primerApellido, segundoApellido }.Where(parte => !string.IsNullOrWhiteSpace(parte)));

    /// <summary>Patrón para búsquedas con LIKE que contienen el texto indicado.</summary>
    public static string CrearPatronContiene(string texto) => $"%{texto.Trim()}%";
}
