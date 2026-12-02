import type { TonoInsignia } from '../utilidades/estado'

interface PropiedadInsignia {
  tono: TonoInsignia
  texto: string
}

export function Insignia({ tono, texto }: PropiedadInsignia) {
  return <span className={`insignia insignia-${tono}`}>{texto}</span>
}

export function InsigniaActivo({ esActivo }: { esActivo: boolean }) {
  return <Insignia tono={esActivo ? 'exito' : 'neutro'} texto={esActivo ? 'Activo' : 'Inactivo'} />
}
