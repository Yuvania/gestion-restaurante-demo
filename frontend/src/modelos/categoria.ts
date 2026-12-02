/** Categoría tal como la devuelve la API. */
export interface Categoria {
  idCategoria: number
  nombre: string
  descripcion: string | null
  esActivo: boolean
  fechaCreacion: string
  fechaModificacion: string | null
  cantidadProducto: number
}

/** Datos para registrar o modificar una categoría. */
export interface CategoriaSolicitud {
  nombre: string
  descripcion: string | null
}
