export type EstadoMesa = 'Disponible' | 'Ocupada' | 'Inactiva'

export const listaEstadoMesa: EstadoMesa[] = ['Disponible', 'Ocupada', 'Inactiva']

/** Mesa tal como la devuelve la API. */
export interface Mesa {
  idMesa: number
  numeroMesa: number
  capacidad: number
  estado: EstadoMesa
  esActivo: boolean
  fechaCreacion: string
  idPedidoActivo: number | null
}

/** Datos para registrar o modificar una mesa. */
export interface MesaSolicitud {
  numeroMesa: number
  capacidad: number
}
