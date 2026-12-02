/** Validaciones de formularios. Replican las del backend para avisar antes de enviar. */

export const LONGITUD_TELEFONO = 8

const patronTelefono = /^\d{8}$/
const patronCorreo = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

export type ErrorFormulario<T> = Partial<Record<keyof T, string>>

export function validarObligatorio(valor: string, nombreCampo: string, minimo = 2, maximo = 100): string | undefined {
  const texto = valor.trim()
  if (texto === '') {
    return `${nombreCampo} es obligatorio.`
  }
  if (texto.length < minimo || texto.length > maximo) {
    return `${nombreCampo} debe tener entre ${minimo} y ${maximo} caracteres.`
  }
  return undefined
}

export function validarLongitudMaxima(valor: string, nombreCampo: string, maximo: number): string | undefined {
  return valor.trim().length > maximo ? `${nombreCampo} no puede superar ${maximo} caracteres.` : undefined
}

/** Teléfono opcional: si viene, debe tener 8 dígitos (se ignoran guiones y espacios). */
export function validarTelefono(valor: string): string | undefined {
  const limpio = limpiarTelefono(valor)
  if (limpio === '') {
    return undefined
  }
  return patronTelefono.test(limpio) ? undefined : `El teléfono debe tener ${LONGITUD_TELEFONO} dígitos.`
}

export function limpiarTelefono(valor: string): string {
  return valor.replace(/[\s-]/g, '')
}

/** Correo opcional: si viene, debe tener formato válido. */
export function validarCorreo(valor: string): string | undefined {
  const texto = valor.trim()
  if (texto === '') {
    return undefined
  }
  return patronCorreo.test(texto) ? undefined : 'El correo electrónico no tiene un formato válido.'
}

export function validarEnteroEnRango(valor: string, nombreCampo: string, minimo: number, maximo: number): string | undefined {
  const numero = Number(valor)
  if (valor.trim() === '' || !Number.isInteger(numero)) {
    return `${nombreCampo} debe ser un número entero.`
  }
  if (numero < minimo || numero > maximo) {
    return `${nombreCampo} debe estar entre ${minimo} y ${maximo}.`
  }
  return undefined
}

/** Devuelve el texto recortado o null si queda vacío. */
export function textoOpcional(valor: string): string | null {
  const texto = valor.trim()
  return texto === '' ? null : texto
}

export function tieneError<T>(error: ErrorFormulario<T>): boolean {
  return Object.values(error).some((mensaje) => mensaje !== undefined)
}

/** Muestra 88001001 como 8800-1001. */
export function formatearTelefono(telefono: string | null): string {
  if (!telefono) {
    return '—'
  }
  return telefono.length === LONGITUD_TELEFONO ? `${telefono.slice(0, 4)}-${telefono.slice(4)}` : telefono
}
