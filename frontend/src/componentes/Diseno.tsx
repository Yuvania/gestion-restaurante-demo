import { Outlet } from 'react-router-dom'
import { MenuLateral } from './MenuLateral'

/** Estructura común: menú lateral y contenido de la página. */
export function Diseno() {
  return (
    <div className="diseno">
      <MenuLateral />
      <main className="contenido">
        <Outlet />
      </main>
    </div>
  )
}
