namespace GestionRestaurante.Excepciones;

/// <summary>
/// Se lanza cuando una operación incumple una regla de negocio (HTTP 400).
/// </summary>
public class ExcepcionNegocio : Exception
{
    public ExcepcionNegocio(string mensaje)
        : base(mensaje)
    {
    }
}
