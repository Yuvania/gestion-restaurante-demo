import { useCallback, useEffect, useRef, useState } from 'react'
import { obtenerMensajeError } from '../servicios/clienteHttp'

interface ResultadoCarga<T> {
  claveSolicitud: string
  dato: T | null
  error: string | null
}

/**
 * Hook (por convención de React su nombre empieza con «use»).
 * Carga datos de la API y expone el dato, el estado de carga y el error.
 * Vuelve a cargar cuando cambian los valores de listaDependencia o al llamar a recargar().
 */
export function useCarga<T>(cargar: () => Promise<T>, listaDependencia: unknown[]) {
  const [version, setVersion] = useState(0)
  const claveSolicitud = `${JSON.stringify(listaDependencia)}#${version}`
  const [resultado, setResultado] = useState<ResultadoCarga<T> | null>(null)

  // Se guarda la función más reciente sin volver a disparar la carga en cada render.
  const cargarRef = useRef(cargar)
  useEffect(() => {
    cargarRef.current = cargar
  })

  useEffect(() => {
    let vigente = true
    cargarRef
      .current()
      .then((dato) => {
        if (vigente) {
          setResultado({ claveSolicitud, dato, error: null })
        }
      })
      .catch((causa: unknown) => {
        if (vigente) {
          setResultado((anterior) => ({ claveSolicitud, dato: anterior?.dato ?? null, error: obtenerMensajeError(causa) }))
        }
      })
    return () => {
      vigente = false
    }
  }, [claveSolicitud])

  const cargando = resultado?.claveSolicitud !== claveSolicitud
  const recargar = useCallback(() => setVersion((valor) => valor + 1), [])
  const setDato = useCallback(
    (dato: T) => setResultado((anterior) => ({ claveSolicitud: anterior?.claveSolicitud ?? '', dato, error: null })),
    [],
  )

  return {
    dato: resultado?.dato ?? null,
    setDato,
    cargando,
    error: cargando ? null : (resultado?.error ?? null),
    recargar,
  }
}

/** Hook: devuelve el valor después de que deja de cambiar durante el tiempo indicado (para buscadores). */
export function useValorDiferido<T>(valor: T, milisegundo = 300): T {
  const [valorDiferido, setValorDiferido] = useState(valor)

  useEffect(() => {
    const temporizador = setTimeout(() => setValorDiferido(valor), milisegundo)
    return () => clearTimeout(temporizador)
  }, [valor, milisegundo])

  return valorDiferido
}
