import { Link, useSearchParams } from 'react-router-dom'
import { CampoFormulario } from '../componentes/CampoFormulario'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { EstadoVacio } from '../componentes/EstadoVacio'
import { Icono } from '../componentes/Icono'
import { IndicadorCarga } from '../componentes/IndicadorCarga'
import { Insignia } from '../componentes/Insignia'
import { MensajeError } from '../componentes/MensajeError'
import { listaEstadoPedido, type EstadoPedido } from '../modelos/pedido'
import { obtenerClientes } from '../servicios/clienteServicio'
import { obtenerMesas } from '../servicios/mesaServicio'
import { obtenerPedidos } from '../servicios/pedidoServicio'
import { etiquetaEstadoPedido, tonoEstadoPedido } from '../utilidades/estado'
import { formatearFechaHora } from '../utilidades/fecha'
import { formatearColon } from '../utilidades/moneda'
import { useCarga } from '../utilidades/useCarga'

/** Historial de pedidos con filtros. Los filtros viven en la dirección para poder compartirlos. */
export function PedidoPagina() {
  const [parametro, setParametro] = useSearchParams()
  const estado = (parametro.get('estado') ?? '') as EstadoPedido | ''
  const fechaInicio = parametro.get('fechaInicio') ?? ''
  const fechaFin = parametro.get('fechaFin') ?? ''
  const idCliente = parametro.get('idCliente') ?? ''
  const idMesa = parametro.get('idMesa') ?? ''

  const cambiarFiltro = (clave: string, valor: string) => {
    const nuevo = new URLSearchParams(parametro)
    if (valor === '') {
      nuevo.delete(clave)
    } else {
      nuevo.set(clave, valor)
    }
    setParametro(nuevo, { replace: true })
  }

  const { dato: listaCliente } = useCarga(() => obtenerClientes(), [])
  const { dato: listaMesa } = useCarga(() => obtenerMesas(), [])
  const { dato: listaPedido, cargando, error, recargar } = useCarga(
    () =>
      obtenerPedidos({
        estado: estado === '' ? undefined : estado,
        fechaInicio: fechaInicio || undefined,
        fechaFin: fechaFin || undefined,
        idCliente: idCliente === '' ? undefined : Number(idCliente),
        idMesa: idMesa === '' ? undefined : Number(idMesa),
      }),
    [estado, fechaInicio, fechaFin, idCliente, idMesa],
  )

  const hayFiltro = [estado, fechaInicio, fechaFin, idCliente, idMesa].some((valor) => valor !== '')

  return (
    <>
      <EncabezadoPagina
        titulo="Pedidos"
        descripcion="Historial de pedidos, del más reciente al más antiguo."
        acciones={
          <Link to="/pedidos/nuevo" className="boton boton-primario">
            <Icono nombre="agregar" /> Nuevo pedido
          </Link>
        }
      />

      <section className="tarjeta">
        <div className="barra-filtro">
          <CampoFormulario etiqueta="Estado" idCampo="filtro-estado-pedido">
            <select id="filtro-estado-pedido" className="control" value={estado} onChange={(evento) => cambiarFiltro('estado', evento.target.value)}>
              <option value="">Todos</option>
              {listaEstadoPedido.map((opcion) => (
                <option key={opcion} value={opcion}>
                  {etiquetaEstadoPedido[opcion]}
                </option>
              ))}
            </select>
          </CampoFormulario>
          <CampoFormulario etiqueta="Desde" idCampo="filtro-fecha-inicio">
            <input
              id="filtro-fecha-inicio"
              className="control"
              type="date"
              value={fechaInicio}
              max={fechaFin || undefined}
              onChange={(evento) => cambiarFiltro('fechaInicio', evento.target.value)}
            />
          </CampoFormulario>
          <CampoFormulario etiqueta="Hasta" idCampo="filtro-fecha-fin">
            <input
              id="filtro-fecha-fin"
              className="control"
              type="date"
              value={fechaFin}
              min={fechaInicio || undefined}
              onChange={(evento) => cambiarFiltro('fechaFin', evento.target.value)}
            />
          </CampoFormulario>
          <CampoFormulario etiqueta="Cliente" idCampo="filtro-cliente">
            <select id="filtro-cliente" className="control" value={idCliente} onChange={(evento) => cambiarFiltro('idCliente', evento.target.value)}>
              <option value="">Todos</option>
              {listaCliente?.map((cliente) => (
                <option key={cliente.idCliente} value={cliente.idCliente}>
                  {cliente.nombreCompleto}
                </option>
              ))}
            </select>
          </CampoFormulario>
          <CampoFormulario etiqueta="Mesa" idCampo="filtro-mesa">
            <select id="filtro-mesa" className="control" value={idMesa} onChange={(evento) => cambiarFiltro('idMesa', evento.target.value)}>
              <option value="">Todas</option>
              {listaMesa?.map((mesa) => (
                <option key={mesa.idMesa} value={mesa.idMesa}>
                  Mesa {mesa.numeroMesa}
                </option>
              ))}
            </select>
          </CampoFormulario>
          {hayFiltro && (
            <button type="button" className="boton boton-fantasma" onClick={() => setParametro(new URLSearchParams(), { replace: true })}>
              Limpiar filtros
            </button>
          )}
        </div>

        {error && <MensajeError mensaje={error} alReintentar={recargar} />}
        {cargando && !listaPedido && <IndicadorCarga />}
        {listaPedido && listaPedido.length === 0 && (
          <EstadoVacio titulo="No hay pedidos" descripcion={hayFiltro ? 'Ningún pedido coincide con los filtros.' : 'Registre el primer pedido.'} />
        )}
        {listaPedido && listaPedido.length > 0 && (
          <div className="contenedor-tabla">
            <table className="tabla">
              <thead>
                <tr>
                  <th>Pedido</th>
                  <th>Fecha</th>
                  <th>Cliente</th>
                  <th>Mesa</th>
                  <th className="derecha ocultar-movil">Productos</th>
                  <th className="derecha">Total</th>
                  <th>Estado</th>
                  <th className="acciones" aria-label="Acciones" />
                </tr>
              </thead>
              <tbody>
                {listaPedido.map((pedido) => (
                  <tr key={pedido.idPedido}>
                    <td className="celda-principal">#{pedido.idPedido}</td>
                    <td className="numero">{formatearFechaHora(pedido.fechaPedido)}</td>
                    <td>{pedido.nombreCliente ?? <span className="texto-suave">Sin cliente</span>}</td>
                    <td>{pedido.numeroMesa ? `Mesa ${pedido.numeroMesa}` : <span className="texto-suave">Para llevar</span>}</td>
                    <td className="derecha numero ocultar-movil">{pedido.cantidadProducto}</td>
                    <td className="derecha numero">{formatearColon(pedido.total)}</td>
                    <td>
                      <Insignia tono={tonoEstadoPedido[pedido.estado]} texto={etiquetaEstadoPedido[pedido.estado]} />
                    </td>
                    <td className="acciones">
                      <Link to={`/pedidos/${pedido.idPedido}`} className="boton boton-fantasma">
                        <Icono nombre="ojo" /> Ver
                      </Link>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </>
  )
}
