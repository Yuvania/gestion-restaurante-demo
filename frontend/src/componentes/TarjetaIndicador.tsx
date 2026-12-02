import { Icono, type NombreIcono } from './Icono'

interface PropiedadTarjetaIndicador {
  etiqueta: string
  valor: string | number
  icono: NombreIcono
  tono?: 'primario' | 'exito' | 'aviso' | 'info' | 'neutro'
  ayuda?: string
}

export function TarjetaIndicador({ etiqueta, valor, icono, tono = 'primario', ayuda }: PropiedadTarjetaIndicador) {
  return (
    <div className="tarjeta indicador">
      <div className={`indicador-icono fondo-${tono}`}>
        <Icono nombre={icono} tamano={20} />
      </div>
      <div>
        <div className="indicador-etiqueta">{etiqueta}</div>
        <div className="indicador-valor numero">{valor}</div>
        {ayuda && <div className="indicador-ayuda">{ayuda}</div>}
      </div>
    </div>
  )
}
