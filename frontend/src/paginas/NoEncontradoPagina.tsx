import { Link } from 'react-router-dom'
import { EstadoVacio } from '../componentes/EstadoVacio'

export function NoEncontradoPagina() {
  return (
    <section className="tarjeta">
      <EstadoVacio
        titulo="Página no encontrada"
        descripcion="La dirección no corresponde a ninguna pantalla."
        accion={
          <Link to="/" className="boton boton-primario">
            Ir al panel principal
          </Link>
        }
      />
    </section>
  )
}
