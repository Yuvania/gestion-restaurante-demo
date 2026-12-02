namespace GestionRestaurante.Excepciones;

/// <summary>
/// Se lanza cuando la operación choca con el estado actual de los datos,
/// por ejemplo un número de mesa repetido o una mesa con un pedido activo (HTTP 409).
/// </summary>
public class ExcepcionConflicto : Exception
{
    public ExcepcionConflicto(string mensaje)
        : base(mensaje)
    {
    }
}
