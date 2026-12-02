/** Íconos SVG propios (sin dependencias externas). */
export type NombreIcono =
  | 'panel'
  | 'categoria'
  | 'producto'
  | 'cliente'
  | 'mesa'
  | 'pedido'
  | 'reporte'
  | 'agregar'
  | 'editar'
  | 'eliminar'
  | 'buscar'
  | 'dinero'
  | 'reloj'
  | 'cerrar'
  | 'menu'
  | 'precio'
  | 'ojo'
  | 'alerta'
  | 'cubierto'

const listaTrazo: Record<NombreIcono, string> = {
  panel: 'M3 13h8V3H3zm0 8h8v-6H3zm10 0h8V11h-8zm0-18v6h8V3z',
  categoria: 'M4 4h7v7H4zM13 4h7v7h-7zM4 13h7v7H4zM13 13h7v7h-7z',
  producto: 'M6 2h12l1 6H5zM5 8h14v12a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2z',
  cliente: 'M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zm-8 9a8 8 0 0 1 16 0',
  mesa: 'M3 9h18M5 9v11M19 9v11M8 9V5h8v4',
  pedido: 'M9 4h6v3H9zM6 6h12v15H6zM9 11h6M9 15h4',
  reporte: 'M4 20V10M10 20V4M16 20v-7M22 20H2',
  agregar: 'M12 5v14M5 12h14',
  editar: 'M4 20h4L19 9l-4-4L4 16zM14 6l4 4',
  eliminar: 'M4 7h16M9 7V4h6v3M6 7l1 13h10l1-13',
  buscar: 'M11 18a7 7 0 1 0 0-14 7 7 0 0 0 0 14zm9 3-4.3-4.3',
  dinero: 'M3 6h18v12H3zM12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6z',
  reloj: 'M12 21a9 9 0 1 0 0-18 9 9 0 0 0 0 18zm0-14v5l3 3',
  cerrar: 'M6 6l12 12M18 6 6 18',
  menu: 'M4 7h16M4 12h16M4 17h16',
  precio: 'M20 12l-8 8-9-9V3h8zM7.5 7.5h.01',
  ojo: 'M2 12s4-7 10-7 10 7 10 7-4 7-10 7S2 12 2 12zm10 3a3 3 0 1 0 0-6 3 3 0 0 0 0 6z',
  alerta: 'M12 3 2 20h20zM12 10v4M12 17h.01',
  cubierto: 'M7 3v8a2 2 0 0 0 2 2v8M5 3v6M9 3v6M17 21V3c-2 0-3 3-3 7h3',
}

interface PropiedadIcono {
  nombre: NombreIcono
  tamano?: number
}

export function Icono({ nombre, tamano = 18 }: PropiedadIcono) {
  return (
    <svg
      width={tamano}
      height={tamano}
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth={2}
      strokeLinecap="round"
      strokeLinejoin="round"
      aria-hidden="true"
    >
      <path d={listaTrazo[nombre]} />
    </svg>
  )
}
