import type { EstadoMesa } from '../modelos/mesa'
import type { EstadoPedido } from '../modelos/pedido'

/** Texto que se muestra al usuario para cada estado de pedido. */
export const etiquetaEstadoPedido: Record<EstadoPedido, string> = {
  Pendiente: 'Pendiente',
  EnPreparacion: 'En preparación',
  Completado: 'Completado',
  Cancelado: 'Cancelado',
}

/** Texto del botón para pasar un pedido a cada estado. */
export const accionEstadoPedido: Record<EstadoPedido, string> = {
  Pendiente: 'Volver a pendiente',
  EnPreparacion: 'Enviar a preparación',
  Completado: 'Completar pedido',
  Cancelado: 'Cancelar pedido',
}

export const etiquetaEstadoMesa: Record<EstadoMesa, string> = {
  Disponible: 'Disponible',
  Ocupada: 'Ocupada',
  Inactiva: 'Inactiva',
}

/** Tono visual de la insignia: exito, aviso, info, peligro o neutro. */
export type TonoInsignia = 'exito' | 'aviso' | 'info' | 'peligro' | 'neutro'

export const tonoEstadoPedido: Record<EstadoPedido, TonoInsignia> = {
  Pendiente: 'aviso',
  EnPreparacion: 'info',
  Completado: 'exito',
  Cancelado: 'peligro',
}

export const tonoEstadoMesa: Record<EstadoMesa, TonoInsignia> = {
  Disponible: 'exito',
  Ocupada: 'aviso',
  Inactiva: 'neutro',
}
