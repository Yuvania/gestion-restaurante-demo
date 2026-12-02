import { useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { CampoFormulario } from '../componentes/CampoFormulario'
import { useConfirmacion } from '../componentes/contextoConfirmacion'
import { useNotificacion } from '../componentes/contextoNotificacion'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { Icono } from '../componentes/Icono'
import { GiradorPequeno, IndicadorCarga } from '../componentes/IndicadorCarga'
import { Insignia } from '../componentes/Insignia'
import { MensajeError } from '../componentes/MensajeError'
import { Modal } from '../componentes/Modal'
import { SelectorProducto } from '../componentes/SelectorProducto'
import type { DetallePedido, EstadoPedido, Pedido } from '../modelos/pedido'
import type { Producto } from '../modelos/producto'
import { obtenerMensajeError } from '../servicios/clienteHttp'
import { obtenerClientes } from '../servicios/clienteServicio'
import {
  actualizarDetallePedido,
  actualizarPedido,
  agregarDetallePedido,
  cambiarEstadoPedido,
  eliminarDetallePedido,
  obtenerPedidoPorId,
} from '../servicios/pedidoServicio'
import { obtenerProductos } from '../servicios/productoServicio'
import { accionEstadoPedido, etiquetaEstadoPedido, tonoEstadoPedido } from '../utilidades/estado'
import { formatearFechaHora } from '../utilidades/fecha'
import { formatearColon } from '../utilidades/moneda'
import { useCarga } from '../utilidades/useCarga'
import { textoOpcional } from '../utilidades/validacion'

const claseBotonEstado: Record<EstadoPedido, string> = {
  Pendiente: 'boton-secundario',
  EnPreparacion: 'boton-info',
  Completado: 'boton-exito',
  Cancelado: 'boton-peligro',
}

export function DetallePedidoPagina() {
  const { idPedido } = useParams()
  const id = Number(idPedido)
  const { notificar } = useNotificacion()
  const confirmar = useConfirmacion()
  const [ocupado, setOcupado] = useState(false)
  const [modalProducto, setModalProducto] = useState(false)
  const [modalDato, setModalDato] = useState(false)

  const { dato: pedido, setDato: setPedido, cargando, error, recargar } = useCarga(() => obtenerPedidoPorId(id), [id])
  const cargaProducto = useCarga(() => obtenerProductos({ esActivo: true }), [])

  /** Ejecuta una operación sobre el pedido y muestra el pedido actualizado que devuelve el backend. */
  const ejecutar = async (operacion: () => Promise<Pedido>, mensajeExito: string) => {
    setOcupado(true)
    try {
      setPedido(await operacion())
      notificar(mensajeExito)
      return true
    } catch (causa) {
      notificar(obtenerMensajeError(causa), 'error')
      return false
    } finally {
      setOcupado(false)
    }
  }

  if (cargando && !pedido) {
    return <IndicadorCarga texto="Cargando pedido…" />
  }

  if (error || !pedido) {
    return (
      <>
        <EncabezadoPagina titulo="Pedido" migas={<Link to="/pedidos">← Pedidos</Link>} />
        <section className="tarjeta">
          <MensajeError mensaje={error ?? 'No se encontró el pedido.'} alReintentar={recargar} />
        </section>
      </>
    )
  }

  const cambiarEstado = async (estado: EstadoPedido) => {
    if (estado === 'Cancelado' || estado === 'Completado') {
      const aceptado = await confirmar({
        titulo: estado === 'Cancelado' ? `¿Cancelar el pedido #${pedido.idPedido}?` : `¿Completar el pedido #${pedido.idPedido}?`,
        mensaje:
          (estado === 'Cancelado'
            ? 'El pedido no contará en las ventas.'
            : `Se registrará una venta por ${formatearColon(pedido.total)}.`) +
          (pedido.numeroMesa ? ` La mesa ${pedido.numeroMesa} quedará disponible.` : '') +
          ' Después ya no se podrá modificar.',
        textoConfirmar: estado === 'Cancelado' ? 'Cancelar pedido' : 'Completar',
        esPeligro: estado === 'Cancelado',
      })
      if (!aceptado) {
        return
      }
    }
    await ejecutar(() => cambiarEstadoPedido(pedido.idPedido, estado), `Pedido #${pedido.idPedido}: ${etiquetaEstadoPedido[estado].toLowerCase()}.`)
  }

  const cambiarCantidad = (detalle: DetallePedido, cantidad: number) => {
    if (cantidad < 1) {
      return
    }
    void ejecutar(
      () => actualizarDetallePedido(pedido.idPedido, detalle.idDetallePedido, cantidad, detalle.observaciones),
      `Cantidad de «${detalle.nombreProducto}» actualizada.`,
    )
  }

  const quitarDetalle = async (detalle: DetallePedido) => {
    const aceptado = await confirmar({
      titulo: 'Quitar producto',
      mensaje: `¿Quitar «${detalle.nombreProducto}» del pedido?`,
      textoConfirmar: 'Quitar',
      esPeligro: true,
    })
    if (aceptado) {
      await ejecutar(() => eliminarDetallePedido(pedido.idPedido, detalle.idDetallePedido), `«${detalle.nombreProducto}» se quitó del pedido.`)
    }
  }

  const agregarProducto = async (producto: Producto) => {
    const exito = await ejecutar(
      () => agregarDetallePedido(pedido.idPedido, { idProducto: producto.idProducto, cantidad: 1, observaciones: null }),
      `«${producto.nombre}» agregado al pedido.`,
    )
    if (exito) {
      setModalProducto(false)
    }
  }

  return (
    <>
      <EncabezadoPagina
        titulo={`Pedido #${pedido.idPedido}`}
        descripcion={`Registrado el ${formatearFechaHora(pedido.fechaPedido)}`}
        migas={<Link to="/pedidos">← Pedidos</Link>}
        acciones={pedido.listaEstadoSiguiente.map((estado) => (
          <button
            key={estado}
            type="button"
            className={`boton ${claseBotonEstado[estado]}`}
            disabled={ocupado}
            onClick={() => cambiarEstado(estado)}
          >
            {accionEstadoPedido[estado]}
          </button>
        ))}
      />

      <div className="rejilla rejilla-dos" style={{ gridTemplateColumns: 'minmax(0, 2fr) minmax(260px, 1fr)' }}>
        <section className="tarjeta">
          <div className="tarjeta-titulo">
            <h2>Productos</h2>
            {pedido.permiteModificar && (
              <button type="button" className="boton boton-secundario boton-pequeno" onClick={() => setModalProducto(true)} disabled={ocupado}>
                <Icono nombre="agregar" tamano={16} /> Agregar producto
              </button>
            )}
          </div>
          <div className="contenedor-tabla separacion">
            <table className="tabla">
              <thead>
                <tr>
                  <th>Producto</th>
                  <th className="derecha">Precio unitario</th>
                  <th>Cantidad</th>
                  <th className="derecha">Subtotal</th>
                  {pedido.permiteEliminarDetalle && <th className="acciones" aria-label="Quitar" />}
                </tr>
              </thead>
              <tbody>
                {pedido.listaDetalle.map((detalle) => (
                  <tr key={detalle.idDetallePedido}>
                    <td>
                      <div className="celda-principal">{detalle.nombreProducto}</div>
                      {detalle.observaciones && <div className="celda-secundaria">{detalle.observaciones}</div>}
                    </td>
                    <td className="derecha numero">{formatearColon(detalle.precioUnitario)}</td>
                    <td>
                      {pedido.permiteModificar ? (
                        <span style={{ display: 'inline-flex', alignItems: 'center', gap: 4 }}>
                          <button
                            type="button"
                            className="boton boton-secundario boton-pequeno"
                            aria-label={`Disminuir ${detalle.nombreProducto}`}
                            disabled={ocupado || detalle.cantidad <= 1}
                            onClick={() => cambiarCantidad(detalle, detalle.cantidad - 1)}
                          >
                            −
                          </button>
                          <span className="numero" style={{ minWidth: 28, textAlign: 'center' }}>
                            {detalle.cantidad}
                          </span>
                          <button
                            type="button"
                            className="boton boton-secundario boton-pequeno"
                            aria-label={`Aumentar ${detalle.nombreProducto}`}
                            disabled={ocupado}
                            onClick={() => cambiarCantidad(detalle, detalle.cantidad + 1)}
                          >
                            +
                          </button>
                        </span>
                      ) : (
                        <span className="numero">{detalle.cantidad}</span>
                      )}
                    </td>
                    <td className="derecha numero">{formatearColon(detalle.subtotal)}</td>
                    {pedido.permiteEliminarDetalle && (
                      <td className="acciones">
                        <button
                          type="button"
                          className="boton boton-fantasma peligro"
                          aria-label={`Quitar ${detalle.nombreProducto}`}
                          disabled={ocupado || pedido.listaDetalle.length === 1}
                          title={pedido.listaDetalle.length === 1 ? 'El pedido debe conservar al menos un producto' : undefined}
                          onClick={() => quitarDetalle(detalle)}
                        >
                          <Icono nombre="eliminar" />
                        </button>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
              <tfoot>
                <tr>
                  <td colSpan={3}>Total</td>
                  <td className="derecha numero">{formatearColon(pedido.total)}</td>
                  {pedido.permiteEliminarDetalle && <td />}
                </tr>
              </tfoot>
            </table>
          </div>
          {pedido.estado === 'EnPreparacion' && (
            <div className="alerta alerta-info">
              <p>El pedido está en preparación: se pueden agregar productos y cambiar cantidades, pero no quitar productos.</p>
            </div>
          )}
        </section>

        <section className="tarjeta">
          <div className="tarjeta-titulo">
            <h2>Resumen</h2>
            {pedido.permiteModificar && (
              <button type="button" className="boton boton-fantasma" onClick={() => setModalDato(true)}>
                <Icono nombre="editar" /> Modificar
              </button>
            )}
          </div>
          <div className="tarjeta-cuerpo">
            <dl className="lista-resumen">
              <dt>Estado</dt>
              <dd>
                <Insignia tono={tonoEstadoPedido[pedido.estado]} texto={etiquetaEstadoPedido[pedido.estado]} />
              </dd>
              <dt>Cliente</dt>
              <dd>{pedido.nombreCliente ?? 'Sin cliente'}</dd>
              <dt>Mesa</dt>
              <dd>{pedido.numeroMesa ? `Mesa ${pedido.numeroMesa}` : 'Para llevar'}</dd>
              <dt>Artículos</dt>
              <dd className="numero">{pedido.cantidadProducto}</dd>
              <dt>Modificado</dt>
              <dd>{formatearFechaHora(pedido.fechaModificacion)}</dd>
              <dt>Observaciones</dt>
              <dd style={{ fontWeight: 400 }}>{pedido.observaciones ?? '—'}</dd>
            </dl>
            <div className="separacion">
              <div className="texto-suave texto-pequeno">Total del pedido</div>
              <div className="total-destacado numero">{formatearColon(pedido.total)}</div>
            </div>
          </div>
        </section>
      </div>

      <Modal titulo="Agregar producto" abierto={modalProducto} alCerrar={() => setModalProducto(false)}>
        {cargaProducto.error && <MensajeError mensaje={cargaProducto.error} alReintentar={cargaProducto.recargar} />}
        {cargaProducto.dato ? (
          <SelectorProducto listaProducto={cargaProducto.dato} alAgregar={agregarProducto} deshabilitado={ocupado} />
        ) : (
          <IndicadorCarga />
        )}
      </Modal>

      <Modal titulo="Modificar pedido" abierto={modalDato} alCerrar={() => setModalDato(false)} pequeno>
        <FormularioDatoPedido
          pedido={pedido}
          alCancelar={() => setModalDato(false)}
          alGuardar={async (idCliente, observaciones) => {
            const exito = await ejecutar(() => actualizarPedido(pedido.idPedido, { idCliente, observaciones }), 'Pedido actualizado.')
            if (exito) {
              setModalDato(false)
            }
          }}
        />
      </Modal>
    </>
  )
}

interface PropiedadFormularioDatoPedido {
  pedido: Pedido
  alCancelar: () => void
  alGuardar: (idCliente: number | null, observaciones: string | null) => Promise<void>
}

function FormularioDatoPedido({ pedido, alCancelar, alGuardar }: PropiedadFormularioDatoPedido) {
  const [idCliente, setIdCliente] = useState(pedido.idCliente ? String(pedido.idCliente) : '')
  const [observaciones, setObservaciones] = useState(pedido.observaciones ?? '')
  const [guardando, setGuardando] = useState(false)
  const cargaCliente = useCarga(() => obtenerClientes({ esActivo: true }), [])

  const guardar = async (evento: FormEvent) => {
    evento.preventDefault()
    setGuardando(true)
    try {
      await alGuardar(idCliente === '' ? null : Number(idCliente), textoOpcional(observaciones))
    } finally {
      setGuardando(false)
    }
  }

  return (
    <form onSubmit={guardar} noValidate>
      <CampoFormulario etiqueta="Cliente" idCampo="dato-pedido-cliente">
        <select id="dato-pedido-cliente" className="control" value={idCliente} onChange={(evento) => setIdCliente(evento.target.value)}>
          <option value="">Sin cliente</option>
          {pedido.idCliente && !cargaCliente.dato?.some((cliente) => cliente.idCliente === pedido.idCliente) && (
            <option value={pedido.idCliente}>{pedido.nombreCliente}</option>
          )}
          {cargaCliente.dato?.map((cliente) => (
            <option key={cliente.idCliente} value={cliente.idCliente}>
              {cliente.nombreCompleto}
            </option>
          ))}
        </select>
      </CampoFormulario>
      <CampoFormulario etiqueta="Observaciones" idCampo="dato-pedido-observaciones">
        <textarea
          id="dato-pedido-observaciones"
          className="control"
          maxLength={500}
          value={observaciones}
          onChange={(evento) => setObservaciones(evento.target.value)}
        />
      </CampoFormulario>
      <div className="acciones-formulario">
        <button type="button" className="boton boton-secundario" onClick={alCancelar}>
          Cancelar
        </button>
        <button type="submit" className="boton boton-primario" disabled={guardando}>
          {guardando && <GiradorPequeno />} Guardar
        </button>
      </div>
    </form>
  )
}
