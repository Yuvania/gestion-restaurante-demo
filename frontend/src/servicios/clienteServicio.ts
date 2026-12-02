import type { Cliente, ClienteSolicitud } from '../modelos/cliente'
import { construirConsulta, solicitar } from './clienteHttp'

/** busqueda filtra por nombre, apellidos o teléfono. */
export function obtenerClientes(filtro: { busqueda?: string; esActivo?: boolean } = {}) {
  return solicitar<Cliente[]>(`/api/clientes${construirConsulta(filtro)}`)
}

export function registrarCliente(solicitud: ClienteSolicitud) {
  return solicitar<Cliente>('/api/clientes', 'POST', solicitud)
}

export function actualizarCliente(idCliente: number, solicitud: ClienteSolicitud) {
  return solicitar<Cliente>(`/api/clientes/${idCliente}`, 'PUT', solicitud)
}

export function cambiarEstadoCliente(idCliente: number, esActivo: boolean) {
  return solicitar<Cliente>(`/api/clientes/${idCliente}/estado`, 'PATCH', { esActivo })
}
