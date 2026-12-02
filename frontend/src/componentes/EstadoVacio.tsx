import type { ReactNode } from 'react'

interface PropiedadEstadoVacio {
  titulo: string
  descripcion?: string
  accion?: ReactNode
}

export function EstadoVacio({ titulo, descripcion, accion }: PropiedadEstadoVacio) {
  return (
    <div className="estado-vacio">
      <strong>{titulo}</strong>
      {descripcion && <span>{descripcion}</span>}
      {accion && <div className="separacion">{accion}</div>}
    </div>
  )
}
