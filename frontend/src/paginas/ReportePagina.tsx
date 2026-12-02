import { useState } from 'react'
import { CampoFormulario } from '../componentes/CampoFormulario'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { EstadoVacio } from '../componentes/EstadoVacio'
import { IndicadorCarga } from '../componentes/IndicadorCarga'
import { Insignia } from '../componentes/Insignia'
import { MensajeError } from '../componentes/MensajeError'
import { TarjetaIndicador } from '../componentes/TarjetaIndicador'
import { obtenerCantidadPedidos, obtenerProductosMasVendidos, obtenerVentas } from '../servicios/reporteServicio'
import { etiquetaEstadoPedido, tonoEstadoPedido } from '../utilidades/estado'
import { formatearDiaCorto, formatearFecha, obtenerHoyIso, sumarDia } from '../utilidades/fecha'
import { formatearColon } from '../utilidades/moneda'
import { useCarga } from '../utilidades/useCarga'

type Periodo = 'hoy' | '7' | '30' | 'personalizado'

const DIA_MAXIMO = 366

export function ReportePagina() {
  const hoy = obtenerHoyIso()
  const [periodo, setPeriodo] = useState<Periodo>('7')
  const [fechaInicioPersonalizada, setFechaInicioPersonalizada] = useState(sumarDia(hoy, -13))
  const [fechaFinPersonalizada, setFechaFinPersonalizada] = useState(hoy)

  const [fechaInicio, fechaFin] =
    periodo === 'hoy'
      ? [hoy, hoy]
      : periodo === '7'
        ? [sumarDia(hoy, -6), hoy]
        : periodo === '30'
          ? [sumarDia(hoy, -29), hoy]
          : [fechaInicioPersonalizada, fechaFinPersonalizada]

  const rangoValido = fechaInicio !== '' && fechaFin !== '' && fechaInicio <= fechaFin
  const errorRango = rangoValido ? null : 'La fecha final no puede ser anterior a la fecha inicial.'

  const venta = useCarga(
    () => (rangoValido ? obtenerVentas(fechaInicio, fechaFin) : Promise.resolve(null)),
    [fechaInicio, fechaFin, rangoValido],
  )
  const masVendido = useCarga(
    () => (rangoValido ? obtenerProductosMasVendidos(10, fechaInicio, fechaFin) : Promise.resolve(null)),
    [fechaInicio, fechaFin, rangoValido],
  )
  const cantidadPedido = useCarga(
    () => (rangoValido ? obtenerCantidadPedidos(fechaInicio, fechaFin) : Promise.resolve(null)),
    [fechaInicio, fechaFin, rangoValido],
  )

  const ingresoMaximo = Math.max(1, ...(venta.dato?.listaVentaDiaria ?? []).map((dia) => dia.ingresoTotal))
  const cantidadMaximaProducto = Math.max(1, ...(masVendido.dato ?? []).map((producto) => producto.cantidadVendida))

  return (
    <>
      <EncabezadoPagina
        titulo="Reportes de ventas"
        descripcion="Datos reales de la base SQLite. Las ventas e ingresos solo consideran pedidos completados."
      />

      <section className="tarjeta">
        <div className="barra-filtro" style={{ borderBottom: 'none' }}>
          <CampoFormulario etiqueta="Período" idCampo="reporte-periodo">
            <select id="reporte-periodo" className="control" value={periodo} onChange={(evento) => setPeriodo(evento.target.value as Periodo)}>
              <option value="hoy">Ventas del día</option>
              <option value="7">Últimos 7 días</option>
              <option value="30">Últimos 30 días</option>
              <option value="personalizado">Rango de fechas</option>
            </select>
          </CampoFormulario>
          {periodo === 'personalizado' && (
            <>
              <CampoFormulario etiqueta="Desde" idCampo="reporte-desde">
                <input
                  id="reporte-desde"
                  className="control"
                  type="date"
                  value={fechaInicioPersonalizada}
                  max={fechaFinPersonalizada}
                  onChange={(evento) => setFechaInicioPersonalizada(evento.target.value)}
                />
              </CampoFormulario>
              <CampoFormulario etiqueta="Hasta" idCampo="reporte-hasta">
                <input
                  id="reporte-hasta"
                  className="control"
                  type="date"
                  value={fechaFinPersonalizada}
                  min={fechaInicioPersonalizada}
                  onChange={(evento) => setFechaFinPersonalizada(evento.target.value)}
                />
              </CampoFormulario>
            </>
          )}
          <span className="texto-suave texto-pequeno" style={{ paddingBottom: 10 }}>
            {formatearFecha(fechaInicio)} – {formatearFecha(fechaFin)} · máximo {DIA_MAXIMO} días
          </span>
        </div>
        {errorRango && <MensajeError mensaje={errorRango} />}
      </section>

      {venta.error && (
        <section className="tarjeta separacion">
          <MensajeError mensaje={venta.error} alReintentar={venta.recargar} />
        </section>
      )}
      {venta.cargando && !venta.dato && <IndicadorCarga />}
      {venta.dato && (
        <>
          <div className="rejilla rejilla-indicador separacion">
            <TarjetaIndicador etiqueta="Ingresos totales" valor={formatearColon(venta.dato.ingresoTotal)} icono="dinero" tono="exito" />
            <TarjetaIndicador etiqueta="Pedidos completados" valor={venta.dato.cantidadPedido} icono="pedido" />
            <TarjetaIndicador etiqueta="Ticket promedio" valor={formatearColon(venta.dato.ticketPromedio)} icono="precio" tono="info" />
            <TarjetaIndicador etiqueta="Productos vendidos" valor={venta.dato.cantidadProductoVendido} icono="producto" tono="aviso" />
          </div>

          <section className="tarjeta separacion">
            <div className="tarjeta-titulo">
              <h2>Ventas por día</h2>
            </div>
            {venta.dato.listaVentaDiaria.length > 0 && (
              <div className="grafico-barra" role="img" aria-label="Gráfico de ingresos por día">
                {venta.dato.listaVentaDiaria.map((dia) => (
                  <div
                    key={dia.fecha}
                    className="grafico-columna"
                    title={`${formatearFecha(dia.fecha)}: ${formatearColon(dia.ingresoTotal)} · ${dia.cantidadPedido} pedidos`}
                  >
                    <div
                      className={`grafico-barra-relleno${dia.ingresoTotal === 0 ? ' vacia' : ''}`}
                      style={{ height: `${(dia.ingresoTotal / ingresoMaximo) * 85}%` }}
                    />
                    <span className="grafico-etiqueta">{formatearDiaCorto(dia.fecha)}</span>
                  </div>
                ))}
              </div>
            )}
            <div className="contenedor-tabla">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>Fecha</th>
                    <th className="derecha">Pedidos</th>
                    <th className="derecha">Ingresos</th>
                  </tr>
                </thead>
                <tbody>
                  {venta.dato.listaVentaDiaria
                    .filter((dia) => dia.cantidadPedido > 0)
                    .map((dia) => (
                      <tr key={dia.fecha}>
                        <td>{formatearFecha(dia.fecha)}</td>
                        <td className="derecha numero">{dia.cantidadPedido}</td>
                        <td className="derecha numero">{formatearColon(dia.ingresoTotal)}</td>
                      </tr>
                    ))}
                </tbody>
                <tfoot>
                  <tr>
                    <td>Total</td>
                    <td className="derecha numero">{venta.dato.cantidadPedido}</td>
                    <td className="derecha numero">{formatearColon(venta.dato.ingresoTotal)}</td>
                  </tr>
                </tfoot>
              </table>
            </div>
          </section>
        </>
      )}

      <div className="rejilla rejilla-dos separacion">
        <section className="tarjeta">
          <div className="tarjeta-titulo">
            <h2>Productos más vendidos</h2>
          </div>
          {masVendido.error && <MensajeError mensaje={masVendido.error} alReintentar={masVendido.recargar} />}
          {masVendido.cargando && !masVendido.dato && <IndicadorCarga />}
          {masVendido.dato && masVendido.dato.length === 0 && <EstadoVacio titulo="Sin ventas en el período" />}
          {masVendido.dato && masVendido.dato.length > 0 && (
            <div className="contenedor-tabla separacion">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>#</th>
                    <th>Producto</th>
                    <th className="derecha">Cantidad</th>
                    <th className="derecha">Ingresos</th>
                  </tr>
                </thead>
                <tbody>
                  {masVendido.dato.map((producto, indice) => (
                    <tr key={producto.idProducto}>
                      <td className="numero texto-suave">{indice + 1}</td>
                      <td>
                        <div className="celda-principal">{producto.nombreProducto}</div>
                        <div className="barra-horizontal" style={{ marginTop: 4 }}>
                          <span style={{ width: `${(producto.cantidadVendida / cantidadMaximaProducto) * 100}%` }} />
                        </div>
                        <div className="celda-secundaria">{producto.nombreCategoria}</div>
                      </td>
                      <td className="derecha numero">{producto.cantidadVendida}</td>
                      <td className="derecha numero">{formatearColon(producto.ingresoTotal)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>

        <section className="tarjeta">
          <div className="tarjeta-titulo">
            <h2>Cantidad de pedidos por estado</h2>
          </div>
          {cantidadPedido.error && <MensajeError mensaje={cantidadPedido.error} alReintentar={cantidadPedido.recargar} />}
          {cantidadPedido.cargando && !cantidadPedido.dato && <IndicadorCarga />}
          {cantidadPedido.dato && (
            <div className="contenedor-tabla separacion">
              <table className="tabla">
                <tbody>
                  {cantidadPedido.dato.listaPorEstado.map((registro) => (
                    <tr key={registro.estado}>
                      <td>
                        <Insignia tono={tonoEstadoPedido[registro.estado]} texto={etiquetaEstadoPedido[registro.estado]} />
                      </td>
                      <td className="derecha numero">{registro.cantidadPedido}</td>
                    </tr>
                  ))}
                </tbody>
                <tfoot>
                  <tr>
                    <td>Total de pedidos registrados</td>
                    <td className="derecha numero">{cantidadPedido.dato.cantidadTotal}</td>
                  </tr>
                </tfoot>
              </table>
              <p className="texto-suave texto-pequeno" style={{ padding: '0 16px' }}>
                Incluye todos los estados; los ingresos solo suman los completados.
              </p>
            </div>
          )}
        </section>
      </div>
    </>
  )
}
