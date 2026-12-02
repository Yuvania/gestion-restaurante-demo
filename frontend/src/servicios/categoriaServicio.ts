import type { Categoria, CategoriaSolicitud } from '../modelos/categoria'
import { construirConsulta, solicitar } from './clienteHttp'

export function obtenerCategorias(filtro: { nombre?: string; esActivo?: boolean } = {}) {
  return solicitar<Categoria[]>(`/api/categorias${construirConsulta(filtro)}`)
}

export function registrarCategoria(solicitud: CategoriaSolicitud) {
  return solicitar<Categoria>('/api/categorias', 'POST', solicitud)
}

export function actualizarCategoria(idCategoria: number, solicitud: CategoriaSolicitud) {
  return solicitar<Categoria>(`/api/categorias/${idCategoria}`, 'PUT', solicitud)
}

export function cambiarEstadoCategoria(idCategoria: number, esActivo: boolean) {
  return solicitar<Categoria>(`/api/categorias/${idCategoria}/estado`, 'PATCH', { esActivo })
}
