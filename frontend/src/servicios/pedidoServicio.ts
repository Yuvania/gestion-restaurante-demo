import type {
  ActualizarPedidoSolicitud,
  CrearPedidoSolicitud,
  DetallePedidoSolicitud,
  EstadoPedido,
  FiltroPedido,
  Pedido,
  PedidoResumen,
} from '../modelos/pedido'
import { construirConsulta, solicitar } from './clienteHttp'

export function obtenerPedidos(filtro: FiltroPedido = {}) {
  return solicitar<PedidoResumen[]>(`/api/pedidos${construirConsulta({ ...filtro })}`)
}

export function obtenerPedidoPorId(idPedido: number) {
  return solicitar<Pedido>(`/api/pedidos/${idPedido}`)
}

export function registrarPedido(solicitud: CrearPedidoSolicitud) {
  return solicitar<Pedido>('/api/pedidos', 'POST', solicitud)
}

export function actualizarPedido(idPedido: number, solicitud: ActualizarPedidoSolicitud) {
  return solicitar<Pedido>(`/api/pedidos/${idPedido}`, 'PUT', solicitud)
}

export function agregarDetallePedido(idPedido: number, solicitud: DetallePedidoSolicitud) {
  return solicitar<Pedido>(`/api/pedidos/${idPedido}/detalles`, 'POST', solicitud)
}

export function actualizarDetallePedido(idPedido: number, idDetalle: number, cantidad: number, observaciones: string | null) {
  return solicitar<Pedido>(`/api/pedidos/${idPedido}/detalles/${idDetalle}`, 'PUT', { cantidad, observaciones })
}

export function eliminarDetallePedido(idPedido: number, idDetalle: number) {
  return solicitar<Pedido>(`/api/pedidos/${idPedido}/detalles/${idDetalle}`, 'DELETE')
}

export function cambiarEstadoPedido(idPedido: number, estado: EstadoPedido) {
  return solicitar<Pedido>(`/api/pedidos/${idPedido}/estado`, 'PATCH', { estado })
}
