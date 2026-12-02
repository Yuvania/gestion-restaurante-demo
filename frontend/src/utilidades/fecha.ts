/** Utilidades de fechas para mostrar en formato costarricense (dd/mm/aaaa). */

const formateadorFechaHora = new Intl.DateTimeFormat('es-CR', {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

const formateadorFecha = new Intl.DateTimeFormat('es-CR', {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
})

/** "2026-12-02T14:30:00" → "02/12/2026, 02:30 p. m." */
export function formatearFechaHora(fechaIso: string | null | undefined): string {
  if (!fechaIso) {
    return '—'
  }
  return formateadorFechaHora.format(new Date(fechaIso))
}

/** "2026-12-02" → "02/12/2026" (sin desfases de zona horaria). */
export function formatearFecha(fechaIso: string | null | undefined): string {
  if (!fechaIso) {
    return '—'
  }
  const [anio, mes, dia] = fechaIso.slice(0, 10).split('-').map(Number)
  return formateadorFecha.format(new Date(anio, mes - 1, dia))
}

/** Fecha local en formato aaaa-mm-dd, para campos de tipo date y la API. */
export function convertirAFechaIso(fecha: Date): string {
  const anio = fecha.getFullYear()
  const mes = String(fecha.getMonth() + 1).padStart(2, '0')
  const dia = String(fecha.getDate()).padStart(2, '0')
  return `${anio}-${mes}-${dia}`
}

export function obtenerHoyIso(): string {
  return convertirAFechaIso(new Date())
}

/** Suma (o resta) días a una fecha aaaa-mm-dd. */
export function sumarDia(fechaIso: string, cantidadDia: number): string {
  const [anio, mes, dia] = fechaIso.split('-').map(Number)
  return convertirAFechaIso(new Date(anio, mes - 1, dia + cantidadDia))
}

/** "2026-12-02" → "mié 02" para los ejes de gráficos. */
export function formatearDiaCorto(fechaIso: string): string {
  const [anio, mes, dia] = fechaIso.split('-').map(Number)
  const fecha = new Date(anio, mes - 1, dia)
  const nombreDia = new Intl.DateTimeFormat('es-CR', { weekday: 'short' }).format(fecha).replace('.', '')
  return `${nombreDia} ${String(dia).padStart(2, '0')}`
}
