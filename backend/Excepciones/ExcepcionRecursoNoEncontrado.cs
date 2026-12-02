namespace GestionRestaurante.Excepciones;

/// <summary>
/// Se lanza cuando no existe el registro solicitado (HTTP 404).
/// </summary>
public class ExcepcionRecursoNoEncontrado : Exception
{
    public ExcepcionRecursoNoEncontrado(string recurso, int id)
        : base($"No se encontró {recurso} con el identificador {id}.")
    {
    }
}
