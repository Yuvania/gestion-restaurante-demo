import { createContext, useContext } from 'react'

export interface OpcionConfirmacion {
  titulo: string
  mensaje: string
  textoConfirmar?: string
  esPeligro?: boolean
}

export type FuncionConfirmar = (opcion: OpcionConfirmacion) => Promise<boolean>

export const ContextoConfirmacion = createContext<FuncionConfirmar | null>(null)

/** Pide confirmación al usuario antes de una acción. Devuelve true si acepta. */
export function useConfirmacion(): FuncionConfirmar {
  const contexto = useContext(ContextoConfirmacion)
  if (!contexto) {
    throw new Error('useConfirmacion debe usarse dentro de ProveedorConfirmacion.')
  }
  return contexto
}
