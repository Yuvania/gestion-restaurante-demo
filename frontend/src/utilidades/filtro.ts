/** Filtro de estado activo/inactivo usado en los buscadores de los catálogos. */
export type FiltroActivo = 'todos' | 'activo' | 'inactivo'

/** Convierte el filtro de pantalla al parámetro esActivo de la API. */
export function convertirFiltroActivo(filtro: FiltroActivo): boolean | undefined {
  return filtro === 'todos' ? undefined : filtro === 'activo'
}
