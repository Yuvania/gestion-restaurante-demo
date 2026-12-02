import { useState } from 'react'
import { NavLink } from 'react-router-dom'
import { Icono, type NombreIcono } from './Icono'

interface OpcionMenu {
  ruta: string
  texto: string
  icono: NombreIcono
}

const listaOpcionOperacion: OpcionMenu[] = [
  { ruta: '/', texto: 'Panel principal', icono: 'panel' },
  { ruta: '/pedidos', texto: 'Pedidos', icono: 'pedido' },
  { ruta: '/mesas', texto: 'Mesas', icono: 'mesa' },
  { ruta: '/reportes', texto: 'Reportes de ventas', icono: 'reporte' },
]

const listaOpcionCatalogo: OpcionMenu[] = [
  { ruta: '/productos', texto: 'Productos', icono: 'producto' },
  { ruta: '/categorias', texto: 'Categorías', icono: 'categoria' },
  { ruta: '/clientes', texto: 'Clientes', icono: 'cliente' },
]

export function MenuLateral() {
  const [abierto, setAbierto] = useState(false)

  const renderizarOpcion = (opcion: OpcionMenu) => (
    <NavLink
      key={opcion.ruta}
      to={opcion.ruta}
      end={opcion.ruta === '/'}
      className="menu-enlace"
      onClick={() => setAbierto(false)}
    >
      <Icono nombre={opcion.icono} />
      {opcion.texto}
    </NavLink>
  )

  return (
    <aside className={`menu-lateral${abierto ? ' abierto' : ''}`}>
      <div className="menu-cabecera">
        <NavLink to="/" className="menu-marca" onClick={() => setAbierto(false)}>
          <span className="menu-marca-logo">
            <Icono nombre="cubierto" tamano={20} />
          </span>
          <span className="menu-marca-texto">
            <strong>Restaurante</strong>
            <span>Gestión administrativa</span>
          </span>
        </NavLink>
        <button
          type="button"
          className="boton menu-boton-movil"
          aria-label={abierto ? 'Cerrar menú' : 'Abrir menú'}
          aria-expanded={abierto}
          onClick={() => setAbierto((valor) => !valor)}
        >
          <Icono nombre={abierto ? 'cerrar' : 'menu'} />
        </button>
      </div>

      <nav className="menu-navegacion" aria-label="Menú principal">
        <div className="menu-seccion">Operación</div>
        {listaOpcionOperacion.map(renderizarOpcion)}
        <div className="menu-seccion">Catálogos</div>
        {listaOpcionCatalogo.map(renderizarOpcion)}
      </nav>

      <div className="menu-pie">Montos en colones (₡) · Datos ficticios</div>
    </aside>
  )
}
