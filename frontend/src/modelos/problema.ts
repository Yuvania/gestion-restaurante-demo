/** Respuesta de error de la API (ProblemDetails / ValidationProblemDetails). */
export interface Problema {
  status?: number
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}
