import type { Problema } from '../modelos/problema'

/** Dirección del backend. Se puede cambiar con la variable VITE_URL_API (archivo .env.local). */
export const URL_API = (import.meta.env.VITE_URL_API as string | undefined) ?? 'http://localhost:5080'

/** Error devuelto por la API con el mensaje listo para mostrar. */
export class ErrorApi extends Error {
  readonly codigoEstado: number
  readonly listaDetalle: string[]

  constructor(mensaje: string, codigoEstado: number, listaDetalle: string[] = []) {
    super(mensaje)
    this.name = 'ErrorApi'
    this.codigoEstado = codigoEstado
    this.listaDetalle = listaDetalle
  }
}

type ParametroConsulta = Record<string, string | number | boolean | null | undefined>

/** Arma la cadena de consulta omitiendo los valores vacíos. */
export function construirConsulta(parametro: ParametroConsulta): string {
  const busqueda = new URLSearchParams()
  for (const [clave, valor] of Object.entries(parametro)) {
    if (valor !== undefined && valor !== null && valor !== '') {
      busqueda.append(clave, String(valor))
    }
  }
  const texto = busqueda.toString()
  return texto === '' ? '' : `?${texto}`
}

/** Hace una solicitud a la API y devuelve el JSON, o lanza ErrorApi con el mensaje en español. */
export async function solicitar<T>(ruta: string, metodo = 'GET', cuerpo?: unknown): Promise<T> {
  let respuesta: Response
  try {
    respuesta = await fetch(`${URL_API}${ruta}`, {
      method: metodo,
      headers: cuerpo === undefined ? undefined : { 'Content-Type': 'application/json' },
      body: cuerpo === undefined ? undefined : JSON.stringify(cuerpo),
    })
  } catch (causa) {
    console.error('No se pudo conectar con la API', causa)
    throw new ErrorApi(
      `No se pudo conectar con el servidor (${URL_API}). Verifique que el backend esté en ejecución.`,
      0,
    )
  }

  if (!respuesta.ok) {
    throw await convertirRespuestaEnError(respuesta)
  }

  if (respuesta.status === 204) {
    return undefined as T
  }

  return (await respuesta.json()) as T
}

async function convertirRespuestaEnError(respuesta: Response): Promise<ErrorApi> {
  let problema: Problema = {}
  try {
    problema = (await respuesta.json()) as Problema
  } catch (causa) {
    console.warn('La respuesta de error no traía JSON', causa)
  }

  const listaDetalle = problema.errors ? Object.values(problema.errors).flat() : []
  const mensaje =
    problema.detail ??
    (listaDetalle.length > 0 ? listaDetalle.join(' ') : undefined) ??
    problema.title ??
    `La solicitud falló con el código ${respuesta.status}.`

  return new ErrorApi(mensaje, respuesta.status, listaDetalle)
}

/** Mensaje legible de cualquier error capturado. */
export function obtenerMensajeError(causa: unknown): string {
  if (causa instanceof ErrorApi) {
    return causa.message
  }
  if (causa instanceof Error) {
    return causa.message
  }
  return 'Ocurrió un error inesperado.'
}
