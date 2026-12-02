import { useEffect, type ReactNode } from 'react'
import { Icono } from './Icono'

interface PropiedadModal {
  titulo: string
  abierto: boolean
  alCerrar: () => void
  children: ReactNode
  pequeno?: boolean
}

export function Modal({ titulo, abierto, alCerrar, children, pequeno = false }: PropiedadModal) {
  useEffect(() => {
    if (!abierto) {
      return undefined
    }
    const alPresionarTecla = (evento: KeyboardEvent) => {
      if (evento.key === 'Escape') {
        alCerrar()
      }
    }
    window.addEventListener('keydown', alPresionarTecla)
    return () => window.removeEventListener('keydown', alPresionarTecla)
  }, [abierto, alCerrar])

  if (!abierto) {
    return null
  }

  return (
    <div className="fondo-modal" onMouseDown={(evento) => evento.target === evento.currentTarget && alCerrar()}>
      <div className={`modal${pequeno ? ' modal-pequeno' : ''}`} role="dialog" aria-modal="true" aria-labelledby="titulo-modal">
        <div className="modal-encabezado">
          <h2 id="titulo-modal">{titulo}</h2>
          <button type="button" className="boton boton-fantasma" aria-label="Cerrar" onClick={alCerrar}>
            <Icono nombre="cerrar" />
          </button>
        </div>
        <div className="modal-cuerpo">{children}</div>
      </div>
    </div>
  )
}
