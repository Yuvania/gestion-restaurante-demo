// Pruebas de las utilidades de moneda del frontend (Vitest con funciones globales).
import { convertirCentimoAColon, convertirColonACentimo, formatearColon } from '../../frontend/src/utilidades/moneda'

// Intl usa espacios especiales (U+00A0 / U+202F) como separador de miles; se normalizan para comparar.
const normalizarEspacio = (texto: string) => texto.replace(/[  ]/g, ' ')

describe('formatearColon', () => {
  it('muestra los céntimos como colones con el símbolo ₡', () => {
    const texto = normalizarEspacio(formatearColon(350000))
    expect(texto).toContain('₡')
    expect(texto).toContain('3 500,00')
  })

  it('muestra cero colones', () => {
    expect(normalizarEspacio(formatearColon(0))).toContain('0,00')
  })
})

describe('convertirColonACentimo', () => {
  it.each([
    ['3500', 350000],
    ['3500,50', 350050],
    ['3.500,50', 350050],
    ['3.500', 350000],
    ['12.500', 1250000],
    ['3500.5', 350050],
    ['₡ 1 200', 120000],
  ])('convierte "%s" a %i céntimos', (texto, esperado) => {
    expect(convertirColonACentimo(texto)).toBe(esperado)
  })

  it.each(['', 'abc', '12,345,6', '-5', '1,234'])('rechaza "%s"', (texto) => {
    expect(convertirColonACentimo(texto)).toBeNull()
  })
})

describe('convertirCentimoAColon', () => {
  it('divide entre 100', () => {
    expect(convertirCentimoAColon(350050)).toBe(3500.5)
  })
})
