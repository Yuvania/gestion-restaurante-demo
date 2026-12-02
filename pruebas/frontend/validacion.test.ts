// Pruebas de las validaciones de formularios y utilidades de fecha y consulta.
import { construirConsulta } from '../../frontend/src/servicios/clienteHttp'
import { formatearFecha, sumarDia } from '../../frontend/src/utilidades/fecha'
import {
  formatearTelefono,
  limpiarTelefono,
  textoOpcional,
  validarCorreo,
  validarEnteroEnRango,
  validarObligatorio,
  validarTelefono,
} from '../../frontend/src/utilidades/validacion'

describe('validarTelefono', () => {
  it('acepta 8 dígitos con o sin guion', () => {
    expect(validarTelefono('88001001')).toBeUndefined()
    expect(validarTelefono('8800-1001')).toBeUndefined()
  })

  it('acepta vacío porque el teléfono es opcional', () => {
    expect(validarTelefono('')).toBeUndefined()
  })

  it('rechaza teléfonos que no tienen 8 dígitos', () => {
    expect(validarTelefono('880010')).toBe('El teléfono debe tener 8 dígitos.')
    expect(validarTelefono('8800100A')).toBeDefined()
  })

  it('limpia y formatea el teléfono', () => {
    expect(limpiarTelefono('8800 - 1001')).toBe('88001001')
    expect(formatearTelefono('88001001')).toBe('8800-1001')
    expect(formatearTelefono(null)).toBe('—')
  })
})

describe('validaciones generales', () => {
  it('exige los campos obligatorios', () => {
    expect(validarObligatorio('  ', 'El nombre')).toBe('El nombre es obligatorio.')
    expect(validarObligatorio('A', 'El nombre')).toContain('entre 2 y 100')
    expect(validarObligatorio('Ana', 'El nombre')).toBeUndefined()
  })

  it('valida el correo opcional', () => {
    expect(validarCorreo('')).toBeUndefined()
    expect(validarCorreo('ana@correo.test')).toBeUndefined()
    expect(validarCorreo('ana@')).toBeDefined()
  })

  it('valida enteros en rango', () => {
    expect(validarEnteroEnRango('4', 'La capacidad', 1, 30)).toBeUndefined()
    expect(validarEnteroEnRango('0', 'La capacidad', 1, 30)).toContain('entre 1 y 30')
    expect(validarEnteroEnRango('2.5', 'La capacidad', 1, 30)).toContain('entero')
  })

  it('convierte texto vacío en null', () => {
    expect(textoOpcional('   ')).toBeNull()
    expect(textoOpcional(' hola ')).toBe('hola')
  })
})

describe('fechas y consultas', () => {
  it('suma días cruzando meses', () => {
    expect(sumarDia('2026-12-30', 3)).toBe('2027-01-02')
    expect(sumarDia('2026-03-01', -1)).toBe('2026-02-28')
  })

  it('formatea fechas como dd/mm/aaaa', () => {
    expect(formatearFecha('2026-12-02')).toBe('02/12/2026')
    expect(formatearFecha(null)).toBe('—')
  })

  it('arma la cadena de consulta omitiendo vacíos', () => {
    expect(construirConsulta({ nombre: 'casado', esActivo: true, idCategoria: undefined, vacio: '' })).toBe('?nombre=casado&esActivo=true')
    expect(construirConsulta({})).toBe('')
  })
})
