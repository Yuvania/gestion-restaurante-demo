import { useState, type FormEvent } from 'react'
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
import type { Categoria, CategoriaSolicitud } from '../modelos/categoria'
import {
  actualizarCategoria,
  cambiarEstadoCategoria,
  obtenerCategorias,
  registrarCategoria,
} from '../servicios/categoriaServicio'
import { obtenerMensajeError } from '../servicios/clienteHttp'
import { formatearFecha } from '../utilidades/fecha'
import { convertirFiltroActivo, type FiltroActivo } from '../utilidades/filtro'
import { useCarga, useValorDiferido } from '../utilidades/useCarga'
import { tieneError, textoOpcional, validarLongitudMaxima, validarObligatorio, type ErrorFormulario } from '../utilidades/validacion'

export function CategoriaPagina() {
  const { notificar } = useNotificacion()
  const confirmar = useConfirmacion()
  const [busqueda, setBusqueda] = useState('')
  const [filtroActivo, setFiltroActivo] = useState<FiltroActivo>('todos')
  const busquedaDiferida = useValorDiferido(busqueda)
  const [categoriaEditada, setCategoriaEditada] = useState<Categoria | null>(null)
  const [modalAbierto, setModalAbierto] = useState(false)

  const { dato: listaCategoria, cargando, error, recargar } = useCarga(
    () => obtenerCategorias({ nombre: busquedaDiferida, esActivo: convertirFiltroActivo(filtroActivo) }),
    [busquedaDiferida, filtroActivo],
  )

  const abrirFormulario = (categoria: Categoria | null) => {
    setCategoriaEditada(categoria)
    setModalAbierto(true)
  }

  const alternarEstado = async (categoria: Categoria) => {
    const accion = categoria.esActivo ? 'desactivar' : 'activar'
    const aceptado = await confirmar({
      titulo: `¿${categoria.esActivo ? 'Desactivar' : 'Activar'} categoría?`,
      mensaje: categoria.esActivo
        ? `Los productos de «${categoria.nombre}» no se podrán agregar a pedidos nuevos mientras esté inactiva.`
        : `La categoría «${categoria.nombre}» volverá a estar disponible.`,
      textoConfirmar: categoria.esActivo ? 'Desactivar' : 'Activar',
      esPeligro: categoria.esActivo,
    })
    if (!aceptado) {
      return
    }
    try {
      await cambiarEstadoCategoria(categoria.idCategoria, !categoria.esActivo)
      notificar(`Se pudo ${accion} la categoría «${categoria.nombre}».`)
      recargar()
    } catch (causa) {
      notificar(obtenerMensajeError(causa), 'error')
    }
  }

  return (
    <>
      <EncabezadoPagina
        titulo="Categorías"
        descripcion="Agrupan los productos del menú."
        acciones={
          <button type="button" className="boton boton-primario" onClick={() => abrirFormulario(null)}>
            <Icono nombre="agregar" /> Nueva categoría
          </button>
        }
      />

      <section className="tarjeta">
        <div className="barra-filtro">
          <CampoFormulario etiqueta="Buscar" idCampo="buscar-categoria" className="campo-busqueda">
            <input
              id="buscar-categoria"
              className="control"
              type="search"
              placeholder="Nombre de la categoría"
              value={busqueda}
              onChange={(evento) => setBusqueda(evento.target.value)}
            />
          </CampoFormulario>
          <CampoFormulario etiqueta="Estado" idCampo="filtro-estado-categoria">
            <select
              id="filtro-estado-categoria"
              className="control"
              value={filtroActivo}
              onChange={(evento) => setFiltroActivo(evento.target.value as FiltroActivo)}
            >
              <option value="todos">Todas</option>
              <option value="activo">Activas</option>
              <option value="inactivo">Inactivas</option>
            </select>
          </CampoFormulario>
        </div>

        {error && <MensajeError mensaje={error} alReintentar={recargar} />}
        {cargando && !listaCategoria && <IndicadorCarga />}
        {listaCategoria && listaCategoria.length === 0 && (
          <EstadoVacio titulo="No hay categorías" descripcion="Cambie los filtros o registre una categoría nueva." />
        )}
        {listaCategoria && listaCategoria.length > 0 && (
          <div className="contenedor-tabla">
            <table className="tabla">
              <thead>
                <tr>
                  <th>Nombre</th>
                  <th className="ocultar-movil">Descripción</th>
                  <th className="derecha">Productos</th>
                  <th>Estado</th>
                  <th className="ocultar-movil">Creada</th>
                  <th className="acciones">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {listaCategoria.map((categoria) => (
                  <tr key={categoria.idCategoria} className={categoria.esActivo ? undefined : 'fila-inactiva'}>
                    <td className="celda-principal">{categoria.nombre}</td>
                    <td className="ocultar-movil">{categoria.descripcion ?? '—'}</td>
                    <td className="derecha numero">{categoria.cantidadProducto}</td>
                    <td>
                      <InsigniaActivo esActivo={categoria.esActivo} />
                    </td>
                    <td className="ocultar-movil">{formatearFecha(categoria.fechaCreacion)}</td>
                    <td className="acciones">
                      <button type="button" className="boton boton-fantasma" onClick={() => abrirFormulario(categoria)} title="Modificar">
                        <Icono nombre="editar" /> Modificar
                      </button>
                      <button type="button" className="boton boton-fantasma" onClick={() => alternarEstado(categoria)}>
                        {categoria.esActivo ? 'Desactivar' : 'Activar'}
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>

      <Modal
        titulo={categoriaEditada ? 'Modificar categoría' : 'Nueva categoría'}
        abierto={modalAbierto}
        alCerrar={() => setModalAbierto(false)}
      >
        <FormularioCategoria
          key={categoriaEditada?.idCategoria ?? 'nueva'}
          categoria={categoriaEditada}
          alCancelar={() => setModalAbierto(false)}
          alGuardar={(categoria) => {
            setModalAbierto(false)
            notificar(categoriaEditada ? `Categoría «${categoria.nombre}» actualizada.` : `Categoría «${categoria.nombre}» registrada.`)
            recargar()
          }}
        />
      </Modal>
    </>
  )
}

interface PropiedadFormularioCategoria {
  categoria: Categoria | null
  alCancelar: () => void
  alGuardar: (categoria: Categoria) => void
}

function FormularioCategoria({ categoria, alCancelar, alGuardar }: PropiedadFormularioCategoria) {
  const [nombre, setNombre] = useState(categoria?.nombre ?? '')
  const [descripcion, setDescripcion] = useState(categoria?.descripcion ?? '')
  const [errorCampo, setErrorCampo] = useState<ErrorFormulario<CategoriaSolicitud>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const guardar = async (evento: FormEvent) => {
    evento.preventDefault()
    const error: ErrorFormulario<CategoriaSolicitud> = {
      nombre: validarObligatorio(nombre, 'El nombre'),
      descripcion: validarLongitudMaxima(descripcion, 'La descripción', 250),
    }
    setErrorCampo(error)
    if (tieneError(error)) {
      return
    }

    const solicitud: CategoriaSolicitud = { nombre: nombre.trim(), descripcion: textoOpcional(descripcion) }
    setGuardando(true)
    setErrorGeneral(null)
    try {
      const resultado = categoria
        ? await actualizarCategoria(categoria.idCategoria, solicitud)
        : await registrarCategoria(solicitud)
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
      <CampoFormulario etiqueta="Nombre" idCampo="categoria-nombre" obligatorio error={errorCampo.nombre}>
        <input
          id="categoria-nombre"
          className="control"
          value={nombre}
          maxLength={100}
          aria-invalid={errorCampo.nombre ? true : undefined}
          onChange={(evento) => setNombre(evento.target.value)}
          autoFocus
        />
      </CampoFormulario>
      <CampoFormulario etiqueta="Descripción" idCampo="categoria-descripcion" error={errorCampo.descripcion}>
        <textarea
          id="categoria-descripcion"
          className="control"
          value={descripcion}
          maxLength={250}
          onChange={(evento) => setDescripcion(evento.target.value)}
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
