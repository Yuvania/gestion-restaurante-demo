import type { FiltroProducto, Producto, ProductoSolicitud } from '../modelos/producto'
import { construirConsulta, solicitar } from './clienteHttp'

export function obtenerProductos(filtro: FiltroProducto = {}) {
  return solicitar<Producto[]>(`/api/productos${construirConsulta({ ...filtro })}`)
}

export function registrarProducto(solicitud: ProductoSolicitud) {
  return solicitar<Producto>('/api/productos', 'POST', solicitud)
}

export function actualizarProducto(idProducto: number, solicitud: ProductoSolicitud) {
  return solicitar<Producto>(`/api/productos/${idProducto}`, 'PUT', solicitud)
}

/** El precio va en céntimos de colón. */
export function actualizarPrecioProducto(idProducto: number, precio: number) {
  return solicitar<Producto>(`/api/productos/${idProducto}/precio`, 'PATCH', { precio })
}

export function cambiarEstadoProducto(idProducto: number, esActivo: boolean) {
  return solicitar<Producto>(`/api/productos/${idProducto}/estado`, 'PATCH', { esActivo })
}
