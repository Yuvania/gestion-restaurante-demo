import type { EstadoMesa, Mesa, MesaSolicitud } from '../modelos/mesa'
import { construirConsulta, solicitar } from './clienteHttp'

export function obtenerMesas(estado?: EstadoMesa) {
  return solicitar<Mesa[]>(`/api/mesas${construirConsulta({ estado })}`)
}

/** Disponibilidad: mesas Disponibles con al menos la capacidad indicada. */
export function obtenerMesasDisponibles(capacidadMinima?: number) {
  return solicitar<Mesa[]>(`/api/mesas/disponibles${construirConsulta({ capacidadMinima })}`)
}

export function registrarMesa(solicitud: MesaSolicitud) {
  return solicitar<Mesa>('/api/mesas', 'POST', solicitud)
}

export function actualizarMesa(idMesa: number, solicitud: MesaSolicitud) {
  return solicitar<Mesa>(`/api/mesas/${idMesa}`, 'PUT', solicitud)
}

export function cambiarEstadoMesa(idMesa: number, estado: EstadoMesa) {
  return solicitar<Mesa>(`/api/mesas/${idMesa}/estado`, 'PATCH', { estado })
}
