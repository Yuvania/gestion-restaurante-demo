import { useCallback, useMemo, useState, type ReactNode } from 'react'
import { ContextoNotificacion, type TipoNotificacion } from './contextoNotificacion'
import { Icono } from './Icono'

interface Notificacion {
  id: number
  mensaje: string
  tipo: TipoNotificacion
}

const DURACION_MILISEGUNDO = 4500

export function ProveedorNotificacion({ children }: { children: ReactNode }) {
  const [listaNotificacion, setListaNotificacion] = useState<Notificacion[]>([])

  const cerrar = useCallback((id: number) => {
    setListaNotificacion((lista) => lista.filter((notificacion) => notificacion.id !== id))
  }, [])

  const notificar = useCallback(
    (mensaje: string, tipo: TipoNotificacion = 'exito') => {
      const id = Date.now() + Math.random()
      setListaNotificacion((lista) => [...lista, { id, mensaje, tipo }])
      setTimeout(() => cerrar(id), tipo === 'error' ? DURACION_MILISEGUNDO * 1.5 : DURACION_MILISEGUNDO)
    },
    [cerrar],
  )

  const valor = useMemo(() => ({ notificar }), [notificar])

  return (
    <ContextoNotificacion.Provider value={valor}>
      {children}
      <div className="contenedor-notificacion" aria-live="polite">
        {listaNotificacion.map((notificacion) => (
          <div
            key={notificacion.id}
            className={`notificacion${notificacion.tipo === 'error' ? ' notificacion-error' : ''}`}
            role={notificacion.tipo === 'error' ? 'alert' : 'status'}
          >
            <p>{notificacion.mensaje}</p>
            <button type="button" className="boton boton-fantasma" aria-label="Cerrar mensaje" onClick={() => cerrar(notificacion.id)}>
              <Icono nombre="cerrar" tamano={16} />
            </button>
          </div>
        ))}
      </div>
    </ContextoNotificacion.Provider>
  )
}
