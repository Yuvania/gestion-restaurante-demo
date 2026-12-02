import type { EstadoPedido } from './pedido'

/** Importes en céntimos de colón. Solo pedidos completados. */
export interface VentaDiaria {
  fecha: string
  cantidadPedido: number
  ingresoTotal: number
}

export interface ReporteVenta {
  fechaInicio: string
  fechaFin: string
  cantidadPedido: number
  ingresoTotal: number
  ticketPromedio: number
  cantidadProductoVendido: number
  listaVentaDiaria: VentaDiaria[]
}

export interface ProductoMasVendido {
  idProducto: number
  nombreProducto: string
  nombreCategoria: string
  cantidadVendida: number
  ingresoTotal: number
}

export interface CantidadPedidoPorEstado {
  estado: EstadoPedido
  cantidadPedido: number
}

export interface ReporteCantidadPedido {
  fechaInicio: string
  fechaFin: string
  cantidadTotal: number
  listaPorEstado: CantidadPedidoPorEstado[]
}

export interface ResumenPanel {
  fecha: string
  ventaDelDia: number
  cantidadPedidoCompletadoDelDia: number
  cantidadPedidoActivo: number
  cantidadMesaDisponible: number
  cantidadMesaOcupada: number
  cantidadProductoActivo: number
  cantidadCliente: number
}
