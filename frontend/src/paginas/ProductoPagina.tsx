import { useState, type FormEvent } from 'react'
import { CampoFormulario } from '../componentes/CampoFormulario'
import { useConfirmacion } from '../componentes/contextoConfirmacion'
import { useNotificacion } from '../componentes/contextoNotificacion'
import { EncabezadoPagina } from '../componentes/EncabezadoPagina'
import { EstadoVacio } from '../componentes/EstadoVacio'
import { Icono } from '../componentes/Icono'
import { GiradorPequeno, IndicadorCarga } from '../componentes/IndicadorCarga'
import { Insignia, InsigniaActivo } from '../componentes/Insignia'
import { MensajeError } from '../componentes/MensajeError'
import { Modal } from '../componentes/Modal'
import type { Categoria } from '../modelos/categoria'
import type { Producto, ProductoSolicitud } from '../modelos/producto'
import { obtenerCategorias } from '../servicios/categoriaServicio'
import { obtenerMensajeError } from '../servicios/clienteHttp'
import {
  actualizarPrecioProducto,
  actualizarProducto,
  cambiarEstadoProducto,
  obtenerProductos,
  registrarProducto,
} from '../servicios/productoServicio'
import { convertirFiltroActivo, type FiltroActivo } from '../utilidades/filtro'
import { convertirCentimoAColon, convertirColonACentimo, formatearColon } from '../utilidades/moneda'
import { useCarga, useValorDiferido } from '../utilidades/useCarga'
import { tieneError, textoOpcional, validarLongitudMaxima, validarObligatorio, type ErrorFormulario } from '../utilidades/validacion'

type ModoModal = { tipo: 'formulario'; producto: Producto | null } | { tipo: 'precio'; producto: Producto } | null

export function ProductoPagina() {
  const { notificar } = useNotificacion()
  const confirmar = useConfirmacion()
  const [busqueda, setBusqueda] = useState('')
  const [idCategoria, setIdCategoria] = useState('')
  const [filtroActivo, setFiltroActivo] = useState<FiltroActivo>('todos')
  const busquedaDiferida = useValorDiferido(busqueda)
  const [modo, setModo] = useState<ModoModal>(null)

  const { dato: listaCategoria } = useCarga(() => obtenerCategorias(), [])
  const { dato: listaProducto, cargando, error, recargar } = useCarga(
    () =>
      obtenerProductos({
        nombre: busquedaDiferida,
        idCategoria: idCategoria === '' ? undefined : Number(idCategoria),
        esActivo: convertirFiltroActivo(filtroActivo),
      }),
    [busquedaDiferida, idCategoria, filtroActivo],
  )

  const alternarEstado = async (producto: Producto) => {
    const aceptado = await confirmar({
      titulo: `¿${producto.esActivo ? 'Desactivar' : 'Activar'} producto?`,
      mensaje: producto.esActivo
        ? `«${producto.nombre}» no se podrá agregar a pedidos nuevos. Los pedidos existentes no cambian.`
        : `«${producto.nombre}» volverá a estar disponible para pedidos.`,
      textoConfirmar: producto.esActivo ? 'Desactivar' : 'Activar',
      esPeligro: producto.esActivo,
    })
    if (!aceptado) {
      return
    }
    try {
      await cambiarEstadoProducto(producto.idProducto, !producto.esActivo)
      notificar(`Producto «${producto.nombre}» ${producto.esActivo ? 'desactivado' : 'activado'}.`)
      recargar()
    } catch (causa) {
      notificar(obtenerMensajeError(causa), 'error')
    }
  }

  const cerrarModal = () => setModo(null)

  return (
    <>
      <EncabezadoPagina
        titulo="Productos"
        descripcion="Menú del restaurante, precios y disponibilidad."
        acciones={
          <button type="button" className="boton boton-primario" onClick={() => setModo({ tipo: 'formulario', producto: null })}>
            <Icono nombre="agregar" /> Nuevo producto
          </button>
        }
      />

      <section className="tarjeta">
        <div className="barra-filtro">
          <CampoFormulario etiqueta="Buscar por nombre" idCampo="buscar-producto" className="campo-busqueda">
            <input
              id="buscar-producto"
              className="control"
              type="search"
              placeholder="Ej.: casado"
              value={busqueda}
              onChange={(evento) => setBusqueda(evento.target.value)}
            />
          </CampoFormulario>
          <CampoFormulario etiqueta="Categoría" idCampo="filtro-categoria-producto">
            <select id="filtro-categoria-producto" className="control" value={idCategoria} onChange={(evento) => setIdCategoria(evento.target.value)}>
              <option value="">Todas</option>
              {listaCategoria?.map((categoria) => (
                <option key={categoria.idCategoria} value={categoria.idCategoria}>
                  {categoria.nombre}
                </option>
              ))}
            </select>
          </CampoFormulario>
          <CampoFormulario etiqueta="Estado" idCampo="filtro-estado-producto">
            <select
              id="filtro-estado-producto"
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
        {cargando && !listaProducto && <IndicadorCarga />}
        {listaProducto && listaProducto.length === 0 && (
          <EstadoVacio titulo="No se encontraron productos" descripcion="Cambie la búsqueda o los filtros." />
        )}
        {listaProducto && listaProducto.length > 0 && (
          <div className="contenedor-tabla">
            <table className="tabla">
              <thead>
                <tr>
                  <th>Producto</th>
                  <th>Categoría</th>
                  <th className="derecha">Precio</th>
                  <th>Estado</th>
                  <th className="acciones">Acciones</th>
                </tr>
              </thead>
              <tbody>
                {listaProducto.map((producto) => (
                  <tr key={producto.idProducto} className={producto.esActivo ? undefined : 'fila-inactiva'}>
                    <td>
                      <div className="celda-principal">{producto.nombre}</div>
                      {producto.descripcion && <div className="celda-secundaria">{producto.descripcion}</div>}
                    </td>
                    <td>
                      {producto.nombreCategoria}
                      {!producto.categoriaEsActiva && (
                        <div>
                          <Insignia tono="neutro" texto="Categoría inactiva" />
                        </div>
                      )}
                    </td>
                    <td className="derecha numero">{formatearColon(producto.precio)}</td>
                    <td>
                      <InsigniaActivo esActivo={producto.esActivo} />
                    </td>
                    <td className="acciones">
                      <button type="button" className="boton boton-fantasma" onClick={() => setModo({ tipo: 'precio', producto })}>
                        <Icono nombre="precio" /> Precio
                      </button>
                      <button type="button" className="boton boton-fantasma" onClick={() => setModo({ tipo: 'formulario', producto })}>
                        <Icono nombre="editar" /> Modificar
                      </button>
                      <button type="button" className="boton boton-fantasma" onClick={() => alternarEstado(producto)}>
                        {producto.esActivo ? 'Desactivar' : 'Activar'}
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
        titulo={modo?.tipo === 'formulario' && modo.producto ? 'Modificar producto' : 'Nuevo producto'}
        abierto={modo?.tipo === 'formulario'}
        alCerrar={cerrarModal}
      >
        {modo?.tipo === 'formulario' && (
          <FormularioProducto
            producto={modo.producto}
            listaCategoria={listaCategoria ?? []}
            alCancelar={cerrarModal}
            alGuardar={(producto) => {
              notificar(modo.producto ? `Producto «${producto.nombre}» actualizado.` : `Producto «${producto.nombre}» registrado.`)
              cerrarModal()
              recargar()
            }}
          />
        )}
      </Modal>

      <Modal titulo="Actualizar precio" abierto={modo?.tipo === 'precio'} alCerrar={cerrarModal} pequeno>
        {modo?.tipo === 'precio' && (
          <FormularioPrecio
            producto={modo.producto}
            alCancelar={cerrarModal}
            alGuardar={(producto) => {
              notificar(`Nuevo precio de «${producto.nombre}»: ${formatearColon(producto.precio)}.`)
              cerrarModal()
              recargar()
            }}
          />
        )}
      </Modal>
    </>
  )
}

interface ValorFormularioProducto {
  idCategoria: string
  nombre: string
  descripcion: string
  precio: string
}

function validarPrecio(texto: string): string | undefined {
  const centimo = convertirColonACentimo(texto)
  if (centimo === null) {
    return 'Ingrese un precio válido en colones (hasta 2 decimales).'
  }
  return centimo > 0 ? undefined : 'El precio debe ser mayor que cero.'
}

interface PropiedadFormularioProducto {
  producto: Producto | null
  listaCategoria: Categoria[]
  alCancelar: () => void
  alGuardar: (producto: Producto) => void
}

function FormularioProducto({ producto, listaCategoria, alCancelar, alGuardar }: PropiedadFormularioProducto) {
  const [valor, setValor] = useState<ValorFormularioProducto>({
    idCategoria: producto ? String(producto.idCategoria) : '',
    nombre: producto?.nombre ?? '',
    descripcion: producto?.descripcion ?? '',
    precio: producto ? String(convertirCentimoAColon(producto.precio)) : '',
  })
  const [errorCampo, setErrorCampo] = useState<ErrorFormulario<ValorFormularioProducto>>({})
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  // Al crear solo se ofrecen categorías activas; al modificar se mantiene la actual aunque esté inactiva.
  const listaCategoriaOpcion = listaCategoria.filter(
    (categoria) => categoria.esActivo || categoria.idCategoria === producto?.idCategoria,
  )

  const cambiar = (campo: keyof ValorFormularioProducto, nuevoValor: string) =>
    setValor((anterior) => ({ ...anterior, [campo]: nuevoValor }))

  const guardar = async (evento: FormEvent) => {
    evento.preventDefault()
    const error: ErrorFormulario<ValorFormularioProducto> = {
      idCategoria: valor.idCategoria === '' ? 'Seleccione una categoría.' : undefined,
      nombre: validarObligatorio(valor.nombre, 'El nombre'),
      descripcion: validarLongitudMaxima(valor.descripcion, 'La descripción', 250),
      precio: validarPrecio(valor.precio),
    }
    setErrorCampo(error)
    if (tieneError(error)) {
      return
    }

    const solicitud: ProductoSolicitud = {
      idCategoria: Number(valor.idCategoria),
      nombre: valor.nombre.trim(),
      descripcion: textoOpcional(valor.descripcion),
      precio: convertirColonACentimo(valor.precio) ?? 0,
    }

    setGuardando(true)
    setErrorGeneral(null)
    try {
      const resultado = producto
        ? await actualizarProducto(producto.idProducto, solicitud)
        : await registrarProducto(solicitud)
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
      <CampoFormulario etiqueta="Nombre" idCampo="producto-nombre" obligatorio error={errorCampo.nombre}>
        <input
          id="producto-nombre"
          className="control"
          value={valor.nombre}
          maxLength={100}
          aria-invalid={errorCampo.nombre ? true : undefined}
          onChange={(evento) => cambiar('nombre', evento.target.value)}
          autoFocus
        />
      </CampoFormulario>
      <div className="fila-formulario">
        <CampoFormulario etiqueta="Categoría" idCampo="producto-categoria" obligatorio error={errorCampo.idCategoria}>
          <select
            id="producto-categoria"
            className="control"
            value={valor.idCategoria}
            aria-invalid={errorCampo.idCategoria ? true : undefined}
            onChange={(evento) => cambiar('idCategoria', evento.target.value)}
          >
            <option value="">Seleccione…</option>
            {listaCategoriaOpcion.map((categoria) => (
              <option key={categoria.idCategoria} value={categoria.idCategoria}>
                {categoria.nombre}
                {categoria.esActivo ? '' : ' (inactiva)'}
              </option>
            ))}
          </select>
        </CampoFormulario>
        <CampoFormulario
          etiqueta="Precio (₡)"
          idCampo="producto-precio"
          obligatorio
          error={errorCampo.precio}
          ayuda="En colones, por ejemplo 3500 o 3500,50"
        >
          <input
            id="producto-precio"
            className="control"
            inputMode="decimal"
            value={valor.precio}
            aria-invalid={errorCampo.precio ? true : undefined}
            onChange={(evento) => cambiar('precio', evento.target.value)}
          />
        </CampoFormulario>
      </div>
      <CampoFormulario etiqueta="Descripción" idCampo="producto-descripcion" error={errorCampo.descripcion}>
        <textarea
          id="producto-descripcion"
          className="control"
          value={valor.descripcion}
          maxLength={250}
          onChange={(evento) => cambiar('descripcion', evento.target.value)}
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

interface PropiedadFormularioPrecio {
  producto: Producto
  alCancelar: () => void
  alGuardar: (producto: Producto) => void
}

function FormularioPrecio({ producto, alCancelar, alGuardar }: PropiedadFormularioPrecio) {
  const [precio, setPrecio] = useState(String(convertirCentimoAColon(producto.precio)))
  const [errorPrecio, setErrorPrecio] = useState<string | undefined>()
  const [errorGeneral, setErrorGeneral] = useState<string | null>(null)
  const [guardando, setGuardando] = useState(false)

  const guardar = async (evento: FormEvent) => {
    evento.preventDefault()
    const error = validarPrecio(precio)
    setErrorPrecio(error)
    if (error) {
      return
    }
    setGuardando(true)
    setErrorGeneral(null)
    try {
      alGuardar(await actualizarPrecioProducto(producto.idProducto, convertirColonACentimo(precio) ?? 0))
    } catch (causa) {
      setErrorGeneral(obtenerMensajeError(causa))
    } finally {
      setGuardando(false)
    }
  }

  return (
    <form onSubmit={guardar} noValidate>
      {errorGeneral && <MensajeError mensaje={errorGeneral} />}
      <p className="texto-suave">
        <strong>{producto.nombre}</strong> · precio actual {formatearColon(producto.precio)}. Los pedidos ya registrados conservan su
        precio.
      </p>
      <CampoFormulario etiqueta="Nuevo precio (₡)" idCampo="precio-nuevo" obligatorio error={errorPrecio}>
        <input
          id="precio-nuevo"
          className="control"
          inputMode="decimal"
          value={precio}
          aria-invalid={errorPrecio ? true : undefined}
          onChange={(evento) => setPrecio(evento.target.value)}
          autoFocus
        />
      </CampoFormulario>
      <div className="acciones-formulario">
        <button type="button" className="boton boton-secundario" onClick={alCancelar}>
          Cancelar
        </button>
        <button type="submit" className="boton boton-primario" disabled={guardando}>
          {guardando && <GiradorPequeno />} Actualizar precio
        </button>
      </div>
    </form>
  )
}
