export type EstadoPedido = 'Pendiente' | 'EnPreparacion' | 'Completado' | 'Cancelado'

export const listaEstadoPedido: EstadoPedido[] = ['Pendiente', 'EnPreparacion', 'Completado', 'Cancelado']

/** Línea de un pedido. Importes en céntimos de colón, calculados por el backend. */
export interface DetallePedido {
  idDetallePedido: number
  idProducto: number
  nombreProducto: string
  cantidad: number
  precioUnitario: number
  subtotal: number
  observaciones: string | null
}

/** Pedido sin líneas (historial). */
export interface PedidoResumen {
  idPedido: number
  idCliente: number | null
  nombreCliente: string | null
  idMesa: number | null
  numeroMesa: number | null
  fechaPedido: string
  estado: EstadoPedido
  total: number
  observaciones: string | null
  fechaModificacion: string | null
  cantidadProducto: number
}

/** Pedido completo con sus líneas. */
export interface Pedido extends PedidoResumen {
  listaDetalle: DetallePedido[]
  listaEstadoSiguiente: EstadoPedido[]
  permiteModificar: boolean
  permiteEliminarDetalle: boolean
}

export interface DetallePedidoSolicitud {
  idProducto: number
  cantidad: number
  observaciones: string | null
}

export interface CrearPedidoSolicitud {
  idCliente: number | null
  idMesa: number | null
  observaciones: string | null
  listaDetalle: DetallePedidoSolicitud[]
}

export interface ActualizarPedidoSolicitud {
  idCliente: number | null
  observaciones: string | null
}

export interface FiltroPedido {
  estado?: EstadoPedido
  fechaInicio?: string
  fechaFin?: string
  idCliente?: number
  idMesa?: number
}
