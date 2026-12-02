import { useCallback, useRef, useState, type ReactNode } from 'react'
import { ContextoConfirmacion, type OpcionConfirmacion } from './contextoConfirmacion'
import { Modal } from './Modal'

export function ProveedorConfirmacion({ children }: { children: ReactNode }) {
  const [opcion, setOpcion] = useState<OpcionConfirmacion | null>(null)
  const resolverRef = useRef<((valor: boolean) => void) | null>(null)

  const confirmar = useCallback((nuevaOpcion: OpcionConfirmacion) => {
    setOpcion(nuevaOpcion)
    return new Promise<boolean>((resolver) => {
      resolverRef.current = resolver
    })
  }, [])

  const responder = useCallback((valor: boolean) => {
    resolverRef.current?.(valor)
    resolverRef.current = null
    setOpcion(null)
  }, [])

  const cancelar = useCallback(() => responder(false), [responder])

  return (
    <ContextoConfirmacion.Provider value={confirmar}>
      {children}
      <Modal titulo={opcion?.titulo ?? ''} abierto={opcion !== null} alCerrar={cancelar} pequeno>
        <p>{opcion?.mensaje}</p>
        <div className="acciones-formulario">
          <button type="button" className="boton boton-secundario" onClick={cancelar}>
            Volver
          </button>
          <button
            type="button"
            className={`boton ${opcion?.esPeligro ? 'boton-peligro' : 'boton-primario'}`}
            onClick={() => responder(true)}
            autoFocus
          >
            {opcion?.textoConfirmar ?? 'Confirmar'}
          </button>
        </div>
      </Modal>
    </ContextoConfirmacion.Provider>
  )
}
