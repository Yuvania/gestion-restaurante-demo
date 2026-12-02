import type { ProductoMasVendido, ReporteCantidadPedido, ReporteVenta, ResumenPanel } from '../modelos/reporte'
import { construirConsulta, solicitar } from './clienteHttp'

/** Ventas de un rango (aaaa-mm-dd). Sin fechas devuelve las ventas del día. */
export function obtenerVentas(fechaInicio?: string, fechaFin?: string) {
  return solicitar<ReporteVenta>(`/api/reportes/ventas${construirConsulta({ fechaInicio, fechaFin })}`)
}

export function obtenerVentasDelDia() {
  return solicitar<ReporteVenta>('/api/reportes/ventas-del-dia')
}

export function obtenerProductosMasVendidos(cantidad = 10, fechaInicio?: string, fechaFin?: string) {
  return solicitar<ProductoMasVendido[]>(
    `/api/reportes/productos-mas-vendidos${construirConsulta({ cantidad, fechaInicio, fechaFin })}`,
  )
}

export function obtenerCantidadPedidos(fechaInicio: string, fechaFin: string) {
  return solicitar<ReporteCantidadPedido>(`/api/reportes/cantidad-pedidos${construirConsulta({ fechaInicio, fechaFin })}`)
}

export function obtenerResumenPanel() {
  return solicitar<ResumenPanel>('/api/reportes/resumen')
}
