import { useState, type FormEvent } from 'react'
import { Link } from 'react-router-dom'
import { CampoFormulario } from '../componentes/CampoFormulario'
import { useConfirmacion } from '../componentes/contextoConfirmacion'
import { useNotificacion } from '../componentes/contextoNotificacion'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { EstadoVacio } from '../componentes/EstadoVacio'
import { Icono } from '../componentes/Icono'
import { GiradorPequeno, IndicadorCarga } from '../componentes/IndicadorCarga'
import { InsigniaActivo } from '../componentes/Insignia'
import { MensajeError } from '../componentes/MensajeError'
import { Modal } from '../componentes/Modal'
import type { Cliente, ClienteSolicitud } from '../modelos/cliente'
import { obtenerMensajeError } from '../servicios/clienteHttp'
import { actualizarCliente, cambiarEstadoCliente, obtenerClientes, registrarCliente } from '../servicios/clienteServicio'
import { convertirFiltroActivo, type FiltroActivo } from '../utilidades/filtro'
import { useCarga, useValorDiferido } from '../utilidades/useCarga'
import {
  formatearTelefono,
  limpiarTelefono,
  textoOpcional,
  tieneError,
  validarCorreo,
  validarLongitudMaxima,
  validarObligatorio,
  validarTelefono,
  type ErrorFormulario,
} from '../utilidades/validacion'

export function ClientePagina() {
  const { notificar } = useNotificacion()
  const confirmar = useConfirmacion()
  const [busqueda, setBusqueda] = useState('')
  const [filtroActivo, setFiltroActivo] = useState<FiltroActivo>('todos')
  const busquedaDiferida = useValorDiferido(busqueda)
  const [clienteEditado, setClienteEditado] = useState<Cliente | null>(null)
  const [modalAbierto, setModalAbierto] = useState(false)

  const { dato: listaCliente, cargando, error, recargar } = useCarga(
    () => obtenerClientes({ busqueda: busquedaDiferida, esActivo: convertirFiltroActivo(filtroActivo) }),
    [busquedaDiferida, filtroActivo],
  )

  const abrirFormulario = (cliente: Cliente | null) => {
    setClienteEditado(cliente)
    setModalAbierto(true)
  }

  const alternarEstado = async (cliente: Cliente) => {
    const aceptado = await confirmar({
      titulo: `¿${cliente.esActivo ? 'Desactivar' : 'Activar'} cliente?`,
      mensaje: cliente.esActivo
        ? `${cliente.nombreCompleto} no se podrá asociar a pedidos nuevos. Su historial se conserva.`
        : `${cliente.nombreCompleto} volverá a estar disponible para pedidos.`,
      textoConfirmar: cliente.esActivo ? 'Desactivar' : 'Activar',
      esPeligro: cliente.esActivo,
    })
    if (!aceptado) {
      return
    }
    try {
      await cambiarEstadoCliente(cliente.idCliente, !cliente.esActivo)
      notificar(`Cliente ${cliente.esActivo ? 'desactivado' : 'activado'}.`)
      recargar()
    } catch (causa) {
      notificar(obtenerMensajeError(causa), 'error')
    }
  }

  return (
    <>
      <EncabezadoPagina
        titulo="Clientes"
        descripcion="Clientes que se pueden asociar a los pedidos."
        acciones={
          <button type="button" className="boton boton-primario" onClick={() => abrirFormulario(null)}>
            <Icono nombre="agregar" /> Nuevo cliente
          </button>
        }
      />

      <section className="tarjeta">
        <div className="barra-filtro">
          <CampoFormulario etiqueta="Buscar por nombre o teléfono" idCampo="buscar-cliente" className="campo-busqueda">
            <input
              id="buscar-cliente"
              className="control"
              type="search"
              placeholder="Ej.: María o 8800-1003"
              value={busqueda}
              onChange={(evento) => setBusqueda(evento.target.value)}
            />
          </CampoFormulario>
          <CampoFormulario etiqueta="Estado" idCampo="filtro-estado-cliente">
            <select
              id="filtro-estado-cliente"
              className="control"
              value={filtroActivo}
              onChange={(evento) => setFiltroActivo(evento.target.value as FiltroActivo)}
            >
              <option value="todos">Todos</option>
              <option value="activo">Activos</option>
              <option value="inactivo">Inactivos</option>
            </select>
          </CampoFormulario>
        </div>

        {error && <MensajeError mensaje={error} alReintentar={recargar} />}
        {cargando && !listaCliente && <IndicadorCarga />}
        {listaCliente && listaCliente.length === 0 && (
          <EstadoVacio titulo="No se encontraron clientes" descripcion="Pruebe con otro nombre o teléfono." />
        )}
        {listaCliente && listaCliente.length > 0 && (
          <div className="contenedor-tabla">
            <table className="tabla">
              <thead>
                <tr>
                  <th>Cliente</th>
                  <th>Teléfono</th>
                  <th className="ocultar-movil">Correo electrónico</th>
                  <th className="derecha">Pedidos</th>
                  <th>Estado</th>
                  <th className="acciones">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {listaCliente.map((cliente) => (
                  <tr key={cliente.idCliente} className={cliente.esActivo ? undefined : 'fila-inactiva'}>
                    <td className="celda-principal">{cliente.nombreCompleto}</td>
                    <td className="numero">{formatearTelefono(cliente.telefono)}</td>
                    <td className="ocultar-movil">{cliente.correoElectronico ?? '—'}</td>
                    <td className="derecha numero">
                      {cliente.cantidadPedido > 0 ? (
                        <Link to={`/pedidos?idCliente=${cliente.idCliente}`}>{cliente.cantidadPedido}</Link>
                      ) : (
                        0
                      )}
                    </td>
                    <td>
                      <InsigniaActivo esActivo={cliente.esActivo} />
                    </td>
                    <td className="acciones">
                      <button type="button" className="boton boton-fantasma" onClick={() => abrirFormulario(cliente)}>
                        <Icono nombre="editar" /> Modificar
                      </button>
                      <button type="button" className="boton boton-fantasma" onClick={() => alternarEstado(cliente)}>
                        {cliente.esActivo ? 'Desactivar' : 'Activar'}
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>

      <Modal titulo={clienteEditado ? 'Modificar cliente' : 'Nuevo cliente'} abierto={modalAbierto} alCerrar={() => setModalAbierto(false)}>
        <FormularioCliente
          key={clienteEditado?.idCliente ?? 'nuevo'}
          cliente={clienteEditado}
          alCancelar={() => setModalAbierto(false)}
          alGuardar={(cliente) => {
            setModalAbierto(false)
            notificar(clienteEditado ? `Cliente ${cliente.nombreCompleto} actualizado.` : `Cliente ${cliente.nombreCompleto} registrado.`)
            recargar()
          }}
        />
      </Modal>
    </>
  )
}

interface ValorFormularioCliente {
  nombre: string
  primerApellido: string
  segundoApellido: string
  telefono: string
  correoElectronico: string
}

interface PropiedadFormularioCliente {
  cliente: Cliente | null
  alCancelar: () => void
  alGuardar: (cliente: Cliente) => void
}

function FormularioCliente({ cliente, alCancelar, alGuardar }: PropiedadFormularioCliente) {
  const [valor, setValor] = useState<ValorFormularioCliente>({
    nombre: cliente?.nombre ?? '',
    primerApellido: cliente?.primerApellido ?? '',
    segundoApellido: cliente?.segundoApellido ?? '',
    telefono: cliente?.telefono ?? '',
    correoElectronico: cliente?.correoElectronico ?? '',
  })
  const [errorCampo, setErrorCampo] = useState<ErrorFormulario<ValorFormularioCliente>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const cambiar = (campo: keyof ValorFormularioCliente, nuevoValor: string) =>
    setValor((anterior) => ({ ...anterior, [campo]: nuevoValor }))

  const guardar = async (evento: FormEvent) => {
    evento.preventDefault()
    const error: ErrorFormulario<ValorFormularioCliente> = {
      nombre: validarObligatorio(valor.nombre, 'El nombre'),
      primerApellido: validarLongitudMaxima(valor.primerApellido, 'El primer apellido', 100),
      segundoApellido: validarLongitudMaxima(valor.segundoApellido, 'El segundo apellido', 100),
      telefono: validarTelefono(valor.telefono),
      correoElectronico: validarCorreo(valor.correoElectronico),
    }
    setErrorCampo(error)
    if (tieneError(error)) {
      return
    }

    const solicitud: ClienteSolicitud = {
      nombre: valor.nombre.trim(),
      primerApellido: textoOpcional(valor.primerApellido),
      segundoApellido: textoOpcional(valor.segundoApellido),
      telefono: textoOpcional(limpiarTelefono(valor.telefono)),
      correoElectronico: textoOpcional(valor.correoElectronico),
    }

    setGuardando(true)
    setErrorGeneral(null)
    try {
      const resultado = cliente ? await actualizarCliente(cliente.idCliente, solicitud) : await registrarCliente(solicitud)
      alGuardar(resultado)
    } catch (causa) {
      setErrorGeneral(obtenerMensajeError(causa))
    } finally {
      setGuardando(false)
    }
  }

  return (
    <form onSubmit={guardar} noValidate>
      {errorGeneral && <MensajeError mensaje={errorGeneral} />}
      <CampoFormulario etiqueta="Nombre" idCampo="cliente-nombre" obligatorio error={errorCampo.nombre}>
        <input
          id="cliente-nombre"
          className="control"
          value={valor.nombre}
          maxLength={100}
          aria-invalid={errorCampo.nombre ? true : undefined}
          onChange={(evento) => cambiar('nombre', evento.target.value)}
          autoFocus
        />
      </CampoFormulario>
      <div className="fila-formulario">
        <CampoFormulario etiqueta="Primer apellido" idCampo="cliente-primer-apellido" error={errorCampo.primerApellido}>
          <input
            id="cliente-primer-apellido"
            className="control"
            value={valor.primerApellido}
            maxLength={100}
            onChange={(evento) => cambiar('primerApellido', evento.target.value)}
          />
        </CampoFormulario>
        <CampoFormulario etiqueta="Segundo apellido" idCampo="cliente-segundo-apellido" error={errorCampo.segundoApellido}>
          <input
            id="cliente-segundo-apellido"
            className="control"
            value={valor.segundoApellido}
            maxLength={100}
            onChange={(evento) => cambiar('segundoApellido', evento.target.value)}
          />
        </CampoFormulario>
      </div>
      <div className="fila-formulario">
        <CampoFormulario etiqueta="Teléfono" idCampo="cliente-telefono" error={errorCampo.telefono} ayuda="8 dígitos, por ejemplo 8800-1001">
          <input
            id="cliente-telefono"
            className="control"
            inputMode="tel"
            value={valor.telefono}
            maxLength={9}
            aria-invalid={errorCampo.telefono ? true : undefined}
            onChange={(evento) => cambiar('telefono', evento.target.value)}
          />
        </CampoFormulario>
        <CampoFormulario etiqueta="Correo electrónico" idCampo="cliente-correo" error={errorCampo.correoElectronico}>
          <input
            id="cliente-correo"
            className="control"
            type="email"
            value={valor.correoElectronico}
            maxLength={150}
            aria-invalid={errorCampo.correoElectronico ? true : undefined}
            onChange={(evento) => cambiar('correoElectronico', evento.target.value)}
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
