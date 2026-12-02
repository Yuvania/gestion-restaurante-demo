import type { ReactNode } from 'react'

interface PropiedadCampo {
  etiqueta: string
  idCampo: string
  obligatorio?: boolean
  error?: string
  ayuda?: string
  className?: string
  children: ReactNode
}

export function CampoFormulario({ etiqueta, idCampo, obligatorio, error, ayuda, className, children }: PropiedadCampo) {
  return (
    <div className={`campo${className ? ` ${className}` : ''}`}>
      <label htmlFor={idCampo} className={obligatorio ? 'campo-obligatorio' : undefined}>
        {etiqueta}
      </label>
      {children}
      {error ? (
        <span className="campo-error" id={`${idCampo}-error`}>
          {error}
        </span>
      ) : (
        ayuda && <span className="campo-ayuda">{ayuda}</span>
      )}
    </div>
  )
}
