interface PropiedadIndicadorCarga {
  texto?: string
}

export function IndicadorCarga({ texto = 'Cargando…' }: PropiedadIndicadorCarga) {
  return (
    <div className="indicador-carga" role="status" aria-live="polite">
      <span className="girador" aria-hidden="true" />
      {texto}
    </div>
  )
}

/** Girador pequeño para botones mientras se guarda. */
export function GiradorPequeno() {
  return <span className="girador girador-pequeno" aria-hidden="true" />
}
