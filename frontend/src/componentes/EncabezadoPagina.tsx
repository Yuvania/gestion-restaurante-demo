import type { ReactNode } from 'react'

interface PropiedadEncabezado {
  titulo: string
  descripcion?: string
  acciones?: ReactNode
  migas?: ReactNode
}

export function EncabezadoPagina({ titulo, descripcion, acciones, migas }: PropiedadEncabezado) {
  return (
    <header className="encabezado-pagina">
      <div>
        {migas && <div className="migas">{migas}</div>}
        <h1>{titulo}</h1>
        {descripcion && <p>{descripcion}</p>}
      </div>
      {acciones && <div className="encabezado-acciones">{acciones}</div>}
    </header>
  )
}
