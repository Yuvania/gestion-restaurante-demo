/** Cliente tal como lo devuelve la API. */
export interface Cliente {
  idCliente: number
  nombre: string
  primerApellido: string | null
  segundoApellido: string | null
  nombreCompleto: string
  telefono: string | null
  correoElectronico: string | null
  esActivo: boolean
  fechaCreacion: string
  fechaModificacion: string | null
  cantidadPedido: number
}

/** Datos para registrar o modificar un cliente. */
export interface ClienteSolicitud {
  nombre: string
  primerApellido: string | null
  segundoApellido: string | null
  telefono: string | null
  correoElectronico: string | null
}
