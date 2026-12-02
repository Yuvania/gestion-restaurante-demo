import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { CampoFormulario } from '../componentes/CampoFormulario'
import { useNotificacion } from '../componentes/contextoNotificacion'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { EstadoVacio } from '../componentes/EstadoVacio'
import { Icono } from '../componentes/Icono'
import { GiradorPequeno, IndicadorCarga } from '../componentes/IndicadorCarga'
import { MensajeError } from '../componentes/MensajeError'
import { SelectorProducto } from '../componentes/SelectorProducto'
import type { Producto } from '../modelos/producto'
import { obtenerMensajeError } from '../servicios/clienteHttp'
import { obtenerClientes } from '../servicios/clienteServicio'
import { obtenerMesasDisponibles } from '../servicios/mesaServicio'
import { registrarPedido } from '../servicios/pedidoServicio'
import { obtenerProductos } from '../servicios/productoServicio'
import { formatearColon } from '../utilidades/moneda'
import { useCarga } from '../utilidades/useCarga'
import { textoOpcional } from '../utilidades/validacion'

interface LineaPedido {
  clave: number
  producto: Producto
  cantidad: string
  observaciones: string
}

const CANTIDAD_MAXIMA = 999

/**
 * Registro de un pedido. Aquí solo se eligen productos y cantidades: el subtotal y el
 * total los calcula el backend al registrar el pedido.
 */
export function NuevoPedidoPagina() {
  const navegar = useNavigate()
  const { notificar } = useNotificacion()
  const [idCliente, setIdCliente] = useState('')
  const [idMesa, setIdMesa] = useState('')
  const [observaciones, setObservaciones] = useState('')
  const [listaLinea, setListaLinea] = useState<LineaPedido[]>([])
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const cargaProducto = useCarga(() => obtenerProductos({ esActivo: true }), [])
  const cargaCliente = useCarga(() => obtenerClientes({ esActivo: true }), [])
  const cargaMesa = useCarga(() => obtenerMesasDisponibles(), [])

  const agregarProducto = (producto: Producto) => {
    setListaLinea((lista) => {
      const existente = lista.find((linea) => linea.producto.idProducto === producto.idProducto && linea.observaciones === '')
      if (existente) {
        return lista.map((linea) =>
          linea === existente ? { ...linea, cantidad: String(Math.min(Number(linea.cantidad || 0) + 1, CANTIDAD_MAXIMA)) } : linea,
        )
      }
      return [...lista, { clave: Date.now() + Math.random(), producto, cantidad: '1', observaciones: '' }]
    })
  }

  const cambiarLinea = (clave: number, campo: 'cantidad' | 'observaciones', valor: string) =>
    setListaLinea((lista) => lista.map((linea) => (linea.clave === clave ? { ...linea, [campo]: valor } : linea)))

  const quitarLinea = (clave: number) => setListaLinea((lista) => lista.filter((linea) => linea.clave !== clave))

  const validarCantidad = (texto: string) => {
    const cantidad = Number(texto)
    return Number.isInteger(cantidad) && cantidad > 0 && cantidad <= CANTIDAD_MAXIMA
  }

  const guardar = async (evento: FormEvent) => {
    evento.preventDefault()
    if (listaLinea.length === 0) {
      setErrorGeneral('Agregue al menos un producto al pedido.')
      return
    }
    if (listaLinea.some((linea) => !validarCantidad(linea.cantidad))) {
      setErrorGeneral(`Las cantidades deben ser números enteros entre 1 y ${CANTIDAD_MAXIMA}.`)
      return
    }

    setGuardando(true)
    setErrorGeneral(null)
    try {
      const pedido = await registrarPedido({
        idCliente: idCliente === '' ? null : Number(idCliente),
        idMesa: idMesa === '' ? null : Number(idMesa),
        observaciones: textoOpcional(observaciones),
        listaDetalle: listaLinea.map((linea) => ({
          idProducto: linea.producto.idProducto,
          cantidad: Number(linea.cantidad),
          observaciones: textoOpcional(linea.observaciones),
        })),
      })
      notificar(`Pedido #${pedido.idPedido} registrado por ${formatearColon(pedido.total)}.`)
      navegar(`/pedidos/${pedido.idPedido}`)
    } catch (causa) {
      setErrorGeneral(obtenerMensajeError(causa))
      cargaMesa.recargar()
    } finally {
      setGuardando(false)
    }
  }

  const cantidadArticulo = listaLinea.reduce((suma, linea) => suma + (Number(linea.cantidad) || 0), 0)

  return (
    <>
      <EncabezadoPagina
        titulo="Nuevo pedido"
        descripcion="Seleccione los productos. El cliente y la mesa son opcionales."
        migas={<Link to="/pedidos">← Pedidos</Link>}
      />

      <form onSubmit={guardar} noValidate>
        <div className="rejilla rejilla-dos">
          <section className="tarjeta">
            <div className="tarjeta-titulo">
              <h2>Productos disponibles</h2>
            </div>
            {cargaProducto.error && <MensajeError mensaje={cargaProducto.error} alReintentar={cargaProducto.recargar} />}
            {cargaProducto.cargando && <IndicadorCarga texto="Cargando productos…" />}
            {cargaProducto.dato && <SelectorProducto listaProducto={cargaProducto.dato} alAgregar={agregarProducto} />}
          </section>

          <div className="rejilla">
            <section className="tarjeta">
              <div className="tarjeta-cuerpo">
                <div className="fila-formulario">
                  <CampoFormulario etiqueta="Cliente" idCampo="pedido-cliente">
                    <select id="pedido-cliente" className="control" value={idCliente} onChange={(evento) => setIdCliente(evento.target.value)}>
                      <option value="">Sin cliente</option>
                      {cargaCliente.dato?.map((cliente) => (
                        <option key={cliente.idCliente} value={cliente.idCliente}>
                          {cliente.nombreCompleto}
                        </option>
                      ))}
                    </select>
                  </CampoFormulario>
                  <CampoFormulario etiqueta="Mesa" idCampo="pedido-mesa" ayuda="Solo se muestran las mesas disponibles">
                    <select id="pedido-mesa" className="control" value={idMesa} onChange={(evento) => setIdMesa(evento.target.value)}>
                      <option value="">Sin mesa (para llevar)</option>
                      {cargaMesa.dato?.map((mesa) => (
                        <option key={mesa.idMesa} value={mesa.idMesa}>
                          Mesa {mesa.numeroMesa} · {mesa.capacidad} personas
                        </option>
                      ))}
                    </select>
                  </CampoFormulario>
                </div>
                <CampoFormulario etiqueta="Observaciones" idCampo="pedido-observaciones">
                  <textarea
                    id="pedido-observaciones"
                    className="control"
                    maxLength={500}
                    value={observaciones}
                    onChange={(evento) => setObservaciones(evento.target.value)}
                  />
                </CampoFormulario>
              </div>
            </section>

            <section className="tarjeta">
              <div className="tarjeta-titulo">
                <h2>Productos del pedido</h2>
                <span className="texto-suave texto-pequeno">{cantidadArticulo} artículos</span>
              </div>
              {errorGeneral && <MensajeError mensaje={errorGeneral} />}
              {listaLinea.length === 0 ? (
                <EstadoVacio titulo="Aún no hay productos" descripcion="Use el botón «Agregar» de la lista de productos." />
              ) : (
                <div className="contenedor-tabla">
                  <table className="tabla">
                    <thead>
                      <tr>
                        <th>Producto</th>
                        <th className="derecha">Precio</th>
                        <th>Cantidad</th>
                        <th className="acciones" aria-label="Quitar" />
                      </tr>
                    </thead>
                    <tbody>
                      {listaLinea.map((linea) => (
                        <tr key={linea.clave}>
                          <td>
                            <div className="celda-principal">{linea.producto.nombre}</div>
                            <input
                              className="control texto-pequeno"
                              placeholder="Observaciones (opcional)"
                              aria-label={`Observaciones de ${linea.producto.nombre}`}
                              maxLength={250}
                              value={linea.observaciones}
                              onChange={(evento) => cambiarLinea(linea.clave, 'observaciones', evento.target.value)}
                              style={{ marginTop: 6, minHeight: 32 }}
                            />
                          </td>
                          <td className="derecha numero">{formatearColon(linea.producto.precio)}</td>
                          <td>
                            <input
                              className="control control-pequeno"
                              type="number"
                              min={1}
                              max={CANTIDAD_MAXIMA}
                              aria-label={`Cantidad de ${linea.producto.nombre}`}
                              aria-invalid={validarCantidad(linea.cantidad) ? undefined : true}
                              value={linea.cantidad}
                              onChange={(evento) => cambiarLinea(linea.clave, 'cantidad', evento.target.value)}
                            />
                          </td>
                          <td className="acciones">
                            <button
                              type="button"
                              className="boton boton-fantasma peligro"
                              aria-label={`Quitar ${linea.producto.nombre}`}
                              onClick={() => quitarLinea(linea.clave)}
                            >
                              <Icono nombre="eliminar" />
                            </button>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
              <div className="tarjeta-cuerpo">
                <p className="texto-suave texto-pequeno" style={{ marginTop: 0 }}>
                  El subtotal de cada producto y el total del pedido los calcula el sistema al registrar.
                </p>
                <div className="acciones-formulario">
                  <Link to="/pedidos" className="boton boton-secundario">
                    Cancelar
                  </Link>
                  <button type="submit" className="boton boton-primario" disabled={guardando || listaLinea.length === 0}>
                    {guardando && <GiradorPequeno />} Registrar pedido
                  </button>
                </div>
              </div>
            </section>
          </div>
        </div>
      </form>
    </>
  )
}
