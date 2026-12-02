/** Producto tal como lo devuelve la API. El precio está en céntimos de colón. */
export interface Producto {
  idProducto: number
  idCategoria: number
  nombreCategoria: string
  categoriaEsActiva: boolean
  nombre: string
  descripcion: string | null
  precio: number
  esActivo: boolean
  disponibleParaPedido: boolean
  fechaCreacion: string
  fechaModificacion: string | null
}

/** Datos para registrar o modificar un producto. El precio va en céntimos. */
export interface ProductoSolicitud {
  idCategoria: number
  nombre: string
  descripcion: string | null
  precio: number
}

export interface FiltroProducto {
  nombre?: string
  idCategoria?: number
  esActivo?: boolean
}
