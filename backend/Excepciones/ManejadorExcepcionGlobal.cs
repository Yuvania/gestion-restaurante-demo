using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GestionRestaurante.Excepciones;

/// <summary>
/// Manejo centralizado de excepciones. Convierte las excepciones en respuestas
/// ProblemDetails con mensajes en español y registra los errores inesperados.
/// </summary>
public class ManejadorExcepcionGlobal : IExceptionHandler
{
    private readonly ILogger<ManejadorExcepcionGlobal> _registro;
    private readonly IProblemDetailsService _servicioProblema;

    public ManejadorExcepcionGlobal(ILogger<ManejadorExcepcionGlobal> registro, IProblemDetailsService servicioProblema)
    {
        _registro = registro;
        _servicioProblema = servicioProblema;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext contextoHttp, Exception excepcion, CancellationToken tokenCancelacion)
    {
        var (codigoEstado, titulo, detalle) = excepcion switch
        {
            ExcepcionNegocio => (StatusCodes.Status400BadRequest, "Regla de negocio incumplida", excepcion.Message),
            ExcepcionRecursoNoEncontrado => (StatusCodes.Status404NotFound, "Recurso no encontrado", excepcion.Message),
            ExcepcionConflicto => (StatusCodes.Status409Conflict, "Conflicto con el estado actual", excepcion.Message),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "Solicitud inválida", "La solicitud no tiene un formato válido."),
            _ => (StatusCodes.Status500InternalServerError, "Error interno", "Ocurrió un error inesperado. Intente de nuevo o revise el registro del servidor."),
        };

        if (codigoEstado == StatusCodes.Status500InternalServerError)
        {
            _registro.LogError(excepcion, "Error no controlado al procesar {Metodo} {Ruta}", contextoHttp.Request.Method, contextoHttp.Request.Path);
        }
        else
        {
            _registro.LogInformation("Solicitud rechazada ({CodigoEstado}) en {Metodo} {Ruta}: {Mensaje}", codigoEstado, contextoHttp.Request.Method, contextoHttp.Request.Path, excepcion.Message);
        }

        contextoHttp.Response.StatusCode = codigoEstado;

        return await _servicioProblema.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contextoHttp,
            Exception = excepcion,
            ProblemDetails = new ProblemDetails
            {
                Status = codigoEstado,
                Title = titulo,
                Detail = detalle,
                Instance = contextoHttp.Request.Path,
            },
        });
    }
}
