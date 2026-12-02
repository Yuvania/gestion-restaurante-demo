import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { CampoFormulario } from '../componentes/CampoFormulario'
import { useConfirmacion } from '../componentes/contextoConfirmacion'
import { useNotificacion } from '../componentes/contextoNotificacion'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { EstadoVacio } from '../componentes/EstadoVacio'
import { Icono } from '../componentes/Icono'
import { GiradorPequeno, IndicadorCarga } from '../componentes/IndicadorCarga'
import { Insignia } from '../componentes/Insignia'
import { MensajeError } from '../componentes/MensajeError'
import { Modal } from '../componentes/Modal'
import { listaEstadoMesa, type EstadoMesa, type Mesa, type MesaSolicitud } from '../modelos/mesa'
import { obtenerMensajeError } from '../servicios/clienteHttp'
import { actualizarMesa, cambiarEstadoMesa, obtenerMesas, obtenerMesasDisponibles, registrarMesa } from '../servicios/mesaServicio'
import { etiquetaEstadoMesa, tonoEstadoMesa } from '../utilidades/estado'
import { useCarga } from '../utilidades/useCarga'
import { tieneError, validarEnteroEnRango, type ErrorFormulario } from '../utilidades/validacion'

type Vista = 'todas' | 'disponibilidad'

export function MesaPagina() {
  const { notificar } = useNotificacion()
  const confirmar = useConfirmacion()
  const [vista, setVista] = useState<Vista>('todas')
  const [filtroEstado, setFiltroEstado] = useState<EstadoMesa | ''>('')
  const [cantidadPersona, setCantidadPersona] = useState('')
  const [mesaEditada, setMesaEditada] = useState<Mesa | null>(null)
  const [modalAbierto, setModalAbierto] = useState(false)

  const { dato: listaMesa, cargando, error, recargar } = useCarga(
    () =>
      vista === 'disponibilidad'
        ? obtenerMesasDisponibles(cantidadPersona === '' ? undefined : Number(cantidadPersona))
        : obtenerMesas(filtroEstado === '' ? undefined : filtroEstado),
    [vista, filtroEstado, cantidadPersona],
  )

  const abrirFormulario = (mesa: Mesa | null) => {
    setMesaEditada(mesa)
    setModalAbierto(true)
  }

  const cambiarEstado = async (mesa: Mesa, estado: EstadoMesa) => {
    if (estado === mesa.estado) {
      return
    }
    if (estado === 'Inactiva') {
      const aceptado = await confirmar({
        titulo: '¿Inactivar mesa?',
        mensaje: `La mesa ${mesa.numeroMesa} no podrá recibir pedidos hasta que vuelva a estar disponible.`,
        textoConfirmar: 'Inactivar',
        esPeligro: true,
      })
      if (!aceptado) {
        return
      }
    }
    try {
      await cambiarEstadoMesa(mesa.idMesa, estado)
      notificar(`La mesa ${mesa.numeroMesa} ahora está ${etiquetaEstadoMesa[estado].toLowerCase()}.`)
      recargar()
    } catch (causa) {
      notificar(obtenerMensajeError(causa), 'error')
    }
  }

  return (
    <>
      <EncabezadoPagina
        titulo="Mesas"
        descripcion="Capacidad, estado y disponibilidad del salón."
        acciones={
          <button type="button" className="boton boton-primario" onClick={() => abrirFormulario(null)}>
            <Icono nombre="agregar" /> Nueva mesa
          </button>
        }
      />

      <section className="tarjeta">
        <div className="barra-filtro">
          <CampoFormulario etiqueta="Ver" idCampo="vista-mesa">
            <select id="vista-mesa" className="control" value={vista} onChange={(evento) => setVista(evento.target.value as Vista)}>
              <option value="todas">Todas las mesas</option>
              <option value="disponibilidad">Consultar disponibilidad</option>
            </select>
          </CampoFormulario>
          {vista === 'todas' ? (
            <CampoFormulario etiqueta="Estado" idCampo="filtro-estado-mesa">
              <select
                id="filtro-estado-mesa"
                className="control"
                value={filtroEstado}
                onChange={(evento) => setFiltroEstado(evento.target.value as EstadoMesa | '')}
              >
                <option value="">Todos</option>
                {listaEstadoMesa.map((estado) => (
                  <option key={estado} value={estado}>
                    {etiquetaEstadoMesa[estado]}
                  </option>
                ))}
              </select>
            </CampoFormulario>
          ) : (
            <CampoFormulario etiqueta="Cantidad de personas" idCampo="cantidad-persona">
              <input
                id="cantidad-persona"
                className="control"
                type="number"
                min={1}
                max={30}
                placeholder="Cualquiera"
                value={cantidadPersona}
                onChange={(evento) => setCantidadPersona(evento.target.value)}
              />
            </CampoFormulario>
          )}
        </div>

        {error && <MensajeError mensaje={error} alReintentar={recargar} />}
        {cargando && !listaMesa && <IndicadorCarga />}
        {listaMesa && listaMesa.length === 0 && (
          <EstadoVacio
            titulo={vista === 'disponibilidad' ? 'No hay mesas disponibles' : 'No hay mesas'}
            descripcion={vista === 'disponibilidad' ? 'Pruebe con menos personas o espere a que se libere una mesa.' : undefined}
          />
        )}
        {listaMesa && listaMesa.length > 0 && (
          <div className="rejilla-mesa">
            {listaMesa.map((mesa) => (
              <article key={mesa.idMesa} className={`tarjeta-mesa ${mesa.estado}`}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                  <span className="tarjeta-mesa-numero">Mesa {mesa.numeroMesa}</span>
                  <Insignia tono={tonoEstadoMesa[mesa.estado]} texto={etiquetaEstadoMesa[mesa.estado]} />
                </div>
                <span className="texto-suave">
                  Capacidad: {mesa.capacidad} {mesa.capacidad === 1 ? 'persona' : 'personas'}
                </span>
                {mesa.idPedidoActivo && (
                  <Link to={`/pedidos/${mesa.idPedidoActivo}`} className="texto-pequeno">
                    Ver pedido activo #{mesa.idPedidoActivo}
                  </Link>
                )}
                <div className="tarjeta-mesa-acciones">
                  <select
                    className="control"
                    aria-label={`Estado de la mesa ${mesa.numeroMesa}`}
                    value={mesa.estado}
                    onChange={(evento) => cambiarEstado(mesa, evento.target.value as EstadoMesa)}
                    style={{ flex: 1 }}
                  >
                    {listaEstadoMesa.map((estado) => (
                      <option key={estado} value={estado}>
                        {etiquetaEstadoMesa[estado]}
                      </option>
                    ))}
                  </select>
                  <button type="button" className="boton boton-secundario boton-pequeno" onClick={() => abrirFormulario(mesa)} aria-label={`Modificar mesa ${mesa.numeroMesa}`}>
                    <Icono nombre="editar" />
                  </button>
                </div>
              </article>
            ))}
          </div>
        )}
      </section>

      <Modal titulo={mesaEditada ? `Modificar mesa ${mesaEditada.numeroMesa}` : 'Nueva mesa'} abierto={modalAbierto} alCerrar={() => setModalAbierto(false)} pequeno>
        <FormularioMesa
          key={mesaEditada?.idMesa ?? 'nueva'}
          mesa={mesaEditada}
          alCancelar={() => setModalAbierto(false)}
          alGuardar={(mesa) => {
            setModalAbierto(false)
            notificar(mesaEditada ? `Mesa ${mesa.numeroMesa} actualizada.` : `Mesa ${mesa.numeroMesa} registrada.`)
            recargar()
          }}
        />
      </Modal>
    </>
  )
}

interface ValorFormularioMesa {
  numeroMesa: string
  capacidad: string
}

interface PropiedadFormularioMesa {
  mesa: Mesa | null
  alCancelar: () => void
  alGuardar: (mesa: Mesa) => void
}

function FormularioMesa({ mesa, alCancelar, alGuardar }: PropiedadFormularioMesa) {
  const [valor, setValor] = useState<ValorFormularioMesa>({
    numeroMesa: mesa ? String(mesa.numeroMesa) : '',
    capacidad: mesa ? String(mesa.capacidad) : '4',
  })
  const [errorCampo, setErrorCampo] = useState<ErrorFormulario<ValorFormularioMesa>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const guardar = async (evento: FormEvent) => {
    evento.preventDefault()
    const error: ErrorFormulario<ValorFormularioMesa> = {
      numeroMesa: validarEnteroEnRango(valor.numeroMesa, 'El número de mesa', 1, 999),
      capacidad: validarEnteroEnRango(valor.capacidad, 'La capacidad', 1, 30),
    }
    setErrorCampo(error)
    if (tieneError(error)) {
      return
    }

    const solicitud: MesaSolicitud = { numeroMesa: Number(valor.numeroMesa), capacidad: Number(valor.capacidad) }
    setGuardando(true)
    setErrorGeneral(null)
    try {
      alGuardar(mesa ? await actualizarMesa(mesa.idMesa, solicitud) : await registrarMesa(solicitud))
    } catch (causa) {
      setErrorGeneral(obtenerMensajeError(causa))
    } finally {
      setGuardando(false)
    }
  }

  return (
    <form onSubmit={guardar} noValidate>
      {errorGeneral && <MensajeError mensaje={errorGeneral} />}
      <div className="fila-formulario">
        <CampoFormulario etiqueta="Número de mesa" idCampo="mesa-numero" obligatorio error={errorCampo.numeroMesa}>
          <input
            id="mesa-numero"
            className="control"
            type="number"
            min={1}
            max={999}
            value={valor.numeroMesa}
            aria-invalid={errorCampo.numeroMesa ? true : undefined}
            onChange={(evento) => setValor((anterior) => ({ ...anterior, numeroMesa: evento.target.value }))}
            autoFocus
          />
        </CampoFormulario>
        <CampoFormulario etiqueta="Capacidad (personas)" idCampo="mesa-capacidad" obligatorio error={errorCampo.capacidad}>
          <input
            id="mesa-capacidad"
            className="control"
            type="number"
            min={1}
            max={30}
            value={valor.capacidad}
            aria-invalid={errorCampo.capacidad ? true : undefined}
            onChange={(evento) => setValor((anterior) => ({ ...anterior, capacidad: evento.target.value }))}
          />
        </CampoFormulario>
      </div>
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
