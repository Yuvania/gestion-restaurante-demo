namespace GestionRestaurante.Validaciones;

/// <summary>
/// Valores de las reglas de negocio. Los importes están en céntimos de colón (₡1 = 100).
/// Cambiar un valor aquí cambia la validación en todo el backend.
/// </summary>
public static class ReglaNegocio
{
    /// <summary>El precio de un producto debe ser mayor que cero (mínimo 1 céntimo).</summary>
    public const int PrecioMinimo = 1;

    /// <summary>La cantidad de un producto en un pedido debe ser mayor que cero.</summary>
    public const int CantidadMinima = 1;

    /// <summary>Cantidad máxima de un mismo producto por línea, para evitar errores de digitación.</summary>
    public const int CantidadMaxima = 999;

    /// <summary>Capacidad mínima de una mesa (personas).</summary>
    public const int CapacidadMinimaMesa = 1;

    /// <summary>Capacidad máxima de una mesa (personas).</summary>
    public const int CapacidadMaximaMesa = 30;

    /// <summary>Cantidad de dígitos de un teléfono de Costa Rica.</summary>
    public const int DigitoTelefono = 8;

    /// <summary>Patrón del teléfono: exactamente 8 dígitos, sin guiones ni espacios.</summary>
    public const string PatronTelefono = @"^\d{8}$";

    /// <summary>Rango máximo de días que se puede consultar en un reporte.</summary>
    public const int DiaMaximoReporte = 366;

    /// <summary>Cantidad de productos que devuelve por defecto el reporte de más vendidos.</summary>
    public const int CantidadProductoMasVendidoPorDefecto = 10;
}
