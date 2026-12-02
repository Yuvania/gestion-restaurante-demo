import { Icono } from './Icono'

interface PropiedadMensajeError {
  mensaje: string
  alReintentar?: () => void
}

export function MensajeError({ mensaje, alReintentar }: PropiedadMensajeError) {
  return (
    <div className="alerta alerta-error" role="alert">
      <Icono nombre="alerta" />
      <p>{mensaje}</p>
      {alReintentar && (
        <button type="button" className="boton boton-secundario boton-pequeno" onClick={alReintentar}>
          Reintentar
        </button>
      )}
    </div>
  )
}
