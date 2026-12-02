import { createContext, useContext } from 'react'

export type TipoNotificacion = 'exito' | 'error'

export interface ContextoNotificacionValor {
  notificar: (mensaje: string, tipo?: TipoNotificacion) => void
}

export const ContextoNotificacion = createContext<ContextoNotificacionValor | null>(null)

/** Muestra mensajes de confirmación o de error en la esquina inferior derecha. */
export function useNotificacion(): ContextoNotificacionValor {
  const contexto = useContext(ContextoNotificacion)
  if (!contexto) {
    throw new Error('useNotificacion debe usarse dentro de ProveedorNotificacion.')
  }
  return contexto
}
