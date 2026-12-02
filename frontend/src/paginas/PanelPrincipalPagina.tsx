import { Link } from 'react-router-dom'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { EstadoVacio } from '../componentes/EstadoVacio'
import { Icono } from '../componentes/Icono'
import { IndicadorCarga } from '../componentes/IndicadorCarga'
import { Insignia } from '../componentes/Insignia'
import { MensajeError } from '../componentes/MensajeError'
import { TarjetaIndicador } from '../componentes/TarjetaIndicador'
import { obtenerMesas } from '../servicios/mesaServicio'
import { obtenerPedidos } from '../servicios/pedidoServicio'
import { obtenerProductosMasVendidos, obtenerResumenPanel } from '../servicios/reporteServicio'
import { etiquetaEstadoMesa, etiquetaEstadoPedido, tonoEstadoMesa, tonoEstadoPedido } from '../utilidades/estado'
import { formatearFecha, formatearFechaHora, obtenerHoyIso, sumarDia } from '../utilidades/fecha'
import { formatearColon } from '../utilidades/moneda'
import { useCarga } from '../utilidades/useCarga'

export function PanelPrincipalPagina() {
  const hoy = obtenerHoyIso()
  const resumen = useCarga(() => obtenerResumenPanel(), [])
  const pedidoActivo = useCarga(async () => {
    const [listaPendiente, listaEnPreparacion] = await Promise.all([
      obtenerPedidos({ estado: 'Pendiente' }),
      obtenerPedidos({ estado: 'EnPreparacion' }),
    ])
    return [...listaEnPreparacion, ...listaPendiente].sort((primero, segundo) => primero.fechaPedido.localeCompare(segundo.fechaPedido))
  }, [])
  const masVendido = useCarga(() => obtenerProductosMasVendidos(5, sumarDia(hoy, -6), hoy), [hoy])
  const mesa = useCarga(() => obtenerMesas(), [])

  const recargarTodo = () => {
    resumen.recargar()
    pedidoActivo.recargar()
    masVendido.recargar()
    mesa.recargar()
  }

  const cantidadMaxima = Math.max(1, ...(masVendido.dato ?? []).map((producto) => producto.cantidadVendida))

  return (
    <>
      <EncabezadoPagina
        titulo="Panel principal"
        descripcion={`Resumen del día ${formatearFecha(hoy)}. Las ventas solo cuentan pedidos completados.`}
        acciones={
          <>
            <button type="button" className="boton boton-secundario" onClick={recargarTodo}>
              Actualizar
            </button>
            <Link to="/pedidos/nuevo" className="boton boton-primario">
              <Icono nombre="agregar" /> Nuevo pedido
            </Link>
          </>
        }
      />

      {resumen.error && (
        <section className="tarjeta">
          <MensajeError mensaje={resumen.error} alReintentar={recargarTodo} />
        </section>
      )}
      {resumen.cargando && !resumen.dato && <IndicadorCarga />}
      {resumen.dato && (
        <div className="rejilla rejilla-indicador">
          <TarjetaIndicador etiqueta="Ventas del día" valor={formatearColon(resumen.dato.ventaDelDia)} icono="dinero" tono="exito" />
          <TarjetaIndicador
            etiqueta="Pedidos completados hoy"
            valor={resumen.dato.cantidadPedidoCompletadoDelDia}
            icono="pedido"
            tono="primario"
          />
          <TarjetaIndicador etiqueta="Pedidos activos" valor={resumen.dato.cantidadPedidoActivo} icono="reloj" tono="aviso" ayuda="Pendientes y en preparación" />
          <TarjetaIndicador
            etiqueta="Mesas disponibles"
            valor={`${resumen.dato.cantidadMesaDisponible}`}
            icono="mesa"
            tono="info"
            ayuda={`${resumen.dato.cantidadMesaOcupada} ocupadas`}
          />
        </div>
      )}

      <div className="rejilla rejilla-dos separacion">
        <section className="tarjeta">
          <div className="tarjeta-titulo">
            <h2>Pedidos activos</h2>
            <Link to="/pedidos" className="texto-pequeno">
              Ver historial
            </Link>
          </div>
          {pedidoActivo.error && <MensajeError mensaje={pedidoActivo.error} alReintentar={pedidoActivo.recargar} />}
          {pedidoActivo.cargando && !pedidoActivo.dato && <IndicadorCarga />}
          {pedidoActivo.dato && pedidoActivo.dato.length === 0 && <EstadoVacio titulo="No hay pedidos activos" />}
          {pedidoActivo.dato && pedidoActivo.dato.length > 0 && (
            <div className="contenedor-tabla separacion">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>Pedido</th>
                    <th>Mesa</th>
                    <th className="derecha">Total</th>
                    <th>Estado</th>
                  </tr>
                </thead>
                <tbody>
                  {pedidoActivo.dato.map((pedido) => (
                    <tr key={pedido.idPedido}>
                      <td>
                        <Link to={`/pedidos/${pedido.idPedido}`} className="celda-principal">
                          #{pedido.idPedido}
                        </Link>
                        <div className="celda-secundaria">{formatearFechaHora(pedido.fechaPedido)}</div>
                      </td>
                      <td>{pedido.numeroMesa ? `Mesa ${pedido.numeroMesa}` : 'Para llevar'}</td>
                      <td className="derecha numero">{formatearColon(pedido.total)}</td>
                      <td>
                        <Insignia tono={tonoEstadoPedido[pedido.estado]} texto={etiquetaEstadoPedido[pedido.estado]} />
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>

        <div className="rejilla">
          <section className="tarjeta">
            <div className="tarjeta-titulo">
              <h2>Más vendidos · últimos 7 días</h2>
            </div>
            {masVendido.error && <MensajeError mensaje={masVendido.error} alReintentar={masVendido.recargar} />}
            {masVendido.cargando && !masVendido.dato && <IndicadorCarga />}
            {masVendido.dato && masVendido.dato.length === 0 && <EstadoVacio titulo="Sin ventas en los últimos 7 días" />}
            {masVendido.dato && masVendido.dato.length > 0 && (
              <div className="tarjeta-cuerpo">
                {masVendido.dato.map((producto) => (
                  <div key={producto.idProducto} style={{ marginBottom: 12 }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', gap: 8 }}>
                      <span>{producto.nombreProducto}</span>
                      <span className="numero texto-suave">{producto.cantidadVendida} vendidos</span>
                    </div>
                    <div className="barra-horizontal">
                      <span style={{ width: `${(producto.cantidadVendida / cantidadMaxima) * 100}%` }} />
                    </div>
                  </div>
                ))}
              </div>
            )}
          </section>

          <section className="tarjeta">
            <div className="tarjeta-titulo">
              <h2>Estado de las mesas</h2>
              <Link to="/mesas" className="texto-pequeno">
                Administrar
              </Link>
            </div>
            {mesa.error && <MensajeError mensaje={mesa.error} alReintentar={mesa.recargar} />}
            {mesa.dato && (
              <div className="tarjeta-cuerpo" style={{ display: 'flex', flexWrap: 'wrap', gap: 8 }}>
                {mesa.dato.map((registro) => (
                  <Link
                    key={registro.idMesa}
                    to={registro.idPedidoActivo ? `/pedidos/${registro.idPedidoActivo}` : '/mesas'}
                    style={{ textDecoration: 'none' }}
                    title={`Mesa ${registro.numeroMesa}: ${etiquetaEstadoMesa[registro.estado]}`}
                  >
                    <Insignia tono={tonoEstadoMesa[registro.estado]} texto={`Mesa ${registro.numeroMesa}`} />
                  </Link>
                ))}
              </div>
            )}
          </section>
        </div>
      </div>
    </>
  )
}
