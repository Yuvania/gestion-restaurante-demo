/**
 * Utilidades de moneda. La API maneja los importes como enteros en céntimos de colón
 * (₡1 = 100). Aquí solo se convierte para mostrar o capturar: los cálculos de subtotales
 * y totales los hace siempre el backend.
 */

export const CENTIMO_POR_COLON = 100

const formateadorColon = new Intl.NumberFormat('es-CR', {
  style: 'currency',
  currency: 'CRC',
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
})

/** Muestra un importe en céntimos como colones costarricenses, por ejemplo ₡3 500,00. */
export function formatearColon(centimo: number): string {
  return formateadorColon.format(centimo / CENTIMO_POR_COLON)
}

/** Convierte céntimos a colones para precargar un campo de formulario (3500.5). */
export function convertirCentimoAColon(centimo: number): number {
  return centimo / CENTIMO_POR_COLON
}

/**
 * Convierte lo que escribe el usuario en colones ("3 500", "3500,50", "3.500,50") a céntimos.
 * Devuelve null si el texto no es un número válido.
 */
export function convertirColonACentimo(texto: string): number | null {
  const limpio = texto.trim().replace(/[₡\s]/g, '')
  if (limpio === '') {
    return null
  }

  let normalizado = limpio
  if (/^\d{1,3}(\.\d{3})+$/.test(limpio)) {
    // "3.500" o "12.500" se interpreta con punto de miles.
    normalizado = limpio.replace(/\./g, '')
  } else if (limpio.includes(',')) {
    // Formato costarricense: punto como separador de miles y coma decimal.
    normalizado = limpio.replace(/\./g, '').replace(',', '.')
  }

  if (!/^\d+(\.\d{1,2})?$/.test(normalizado)) {
    return null
  }

  return Math.round(Number(normalizado) * CENTIMO_POR_COLON)
}
