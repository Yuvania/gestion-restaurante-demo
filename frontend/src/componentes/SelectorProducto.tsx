import { useMemo, useState } from 'react'
import type { Producto } from '../modelos/producto'
import { formatearColon } from '../utilidades/moneda'
import { EstadoVacio } from './EstadoVacio'
import { Icono } from './Icono'

interface PropiedadSelectorProducto {
  listaProducto: Producto[]
  alAgregar: (producto: Producto) => void
  deshabilitado?: boolean
}

/**
 * Lista de productos disponibles para pedido (activos y de categoría activa),
 * agrupados por categoría y con buscador por nombre.
 */
export function SelectorProducto({ listaProducto, alAgregar, deshabilitado = false }: PropiedadSelectorProducto) {
  const [busqueda, setBusqueda] = useState('')

  const listaGrupo = useMemo(() => {
    const texto = busqueda.trim().toLocaleLowerCase('es')
    const listaFiltrada = listaProducto.filter(
      (producto) => producto.disponibleParaPedido && (texto === '' || producto.nombre.toLocaleLowerCase('es').includes(texto)),
    )
    const mapa = new Map<string, Producto[]>()
    for (const producto of listaFiltrada) {
      mapa.set(producto.nombreCategoria, [...(mapa.get(producto.nombreCategoria) ?? []), producto])
    }
    return [...mapa.entries()]
  }, [listaProducto, busqueda])

  return (
    <div>
      <div className="barra-filtro">
        <div className="campo campo-busqueda">
          <label htmlFor="buscar-producto-pedido">Buscar producto</label>
          <input
            id="buscar-producto-pedido"
            className="control"
            type="search"
            placeholder="Nombre del producto"
            value={busqueda}
            onChange={(evento) => setBusqueda(evento.target.value)}
          />
        </div>
      </div>
      <div className="selector-producto">
        {listaGrupo.length === 0 && <EstadoVacio titulo="Sin resultados" descripcion="No hay productos disponibles con ese nombre." />}
        {listaGrupo.map(([nombreCategoria, listaDelGrupo]) => (
          <div key={nombreCategoria} className="grupo-producto">
            <h3>{nombreCategoria}</h3>
            {listaDelGrupo.map((producto) => (
              <div key={producto.idProducto} className="opcion-producto">
                <div>
                  <div className="celda-principal">{producto.nombre}</div>
                  <div className="celda-secundaria numero">{formatearColon(producto.precio)}</div>
                </div>
                <button
                  type="button"
                  className="boton boton-secundario boton-pequeno"
                  onClick={() => alAgregar(producto)}
                  disabled={deshabilitado}
                  aria-label={`Agregar ${producto.nombre}`}
                >
                  <Icono nombre="agregar" tamano={16} /> Agregar
                </button>
              </div>
            ))}
          </div>
        ))}
      </div>
    </div>
  )
}
