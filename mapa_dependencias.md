# Mapa de módulos: Gestión de Restaurante Demo

Sistema ficticio de gestión de restaurante (categorías, productos, clientes, mesas, pedidos y reportes). Todos los datos son inventados y viven en un archivo SQLite local; no hay integraciones externas.

Es el punto de partida para saber qué partes del sistema afecta un cambio. El mapa describe módulos, no campos: para saber dónde se usa un campo hay que buscarlo en el código.

## Módulos del backend (`backend/`)

| Módulo | Responsabilidad | Usa |
|---|---|---|
| `Validaciones/ReglaNegocio.cs` | Valores de las reglas: precio mínimo, cantidad mínima y máxima, capacidad de mesa, dígitos y patrón del teléfono, días máximos de un reporte | — |
| `Validaciones/ReglaEstadoPedido.cs` | Transiciones de estado del pedido; qué estados permiten modificar, eliminar productos y liberan la mesa | `EstadoPedido` |
| `Validaciones/ValidadorFechaReporte.cs` | Valida el rango de fechas de los reportes y lo convierte en intervalo | `ReglaNegocio` |
| `Enumeraciones/EstadoPedido.cs` | Estados del pedido: Pendiente, EnPreparacion, Completado, Cancelado | — |
| `Enumeraciones/EstadoMesa.cs` | Estados de la mesa: Disponible, Ocupada, Inactiva | — |
| `Entidades/*.cs` | Categoria, Producto, Cliente, Mesa, Pedido, DetallePedido | `Enumeraciones` |
| `Configuraciones/*Configuracion.cs` | Nombres de tablas y columnas en español, llaves, índices y restricciones de cada entidad | `Entidades` |
| `Datos/ContextoRestaurante.cs` | Contexto de Entity Framework Core sobre SQLite | `Entidades`, `Configuraciones` |
| `Datos/ConfiguracionBaseDatos.cs` | Ubica `restaurante.db` relativo a la carpeta del backend | — |
| `Datos/InicializadorBaseDatos.cs` | Aplica migraciones al iniciar y carga los datos iniciales | `DatosIniciales` |
| `Datos/DatosIniciales.cs` | 5 categorías, 20 productos, 10 clientes, 8 mesas y 15 pedidos; no se duplican | `CalculadoraPedido`, `ReglaEstadoPedido` |
| `Servicios/CalculadoraPedido.cs` | Subtotal (cantidad × precio unitario) y total (suma de subtotales) | `ReglaNegocio` |
| `Servicios/CategoriaServicio.cs` | Registrar, modificar, consultar, activar y desactivar categorías; nombre único | `ContextoRestaurante` |
| `Servicios/ProductoServicio.cs` | Registrar, modificar, buscar, actualizar precio, activar y desactivar productos; categoría activa | `ContextoRestaurante`, `ReglaNegocio` |
| `Servicios/ClienteServicio.cs` | Registrar, modificar, consultar, activar clientes; búsqueda por nombre o teléfono | `ContextoRestaurante` |
| `Servicios/MesaServicio.cs` | Registrar, modificar, capacidad, disponibilidad y estados de mesas; número único; bloqueo con pedido activo | `ContextoRestaurante` |
| `Servicios/PedidoServicio.cs` | Registrar pedidos, agregar, modificar y quitar productos, cambiar estados, ocupar y liberar mesas, historial | `CalculadoraPedido`, `ReglaEstadoPedido`, `ReglaNegocio` |
| `Servicios/ReporteServicio.cs` | Ventas del día y por rango, productos más vendidos, cantidad de pedidos, resumen del panel | `ValidadorFechaReporte` |
| `Excepciones/ManejadorExcepcionGlobal.cs` | Convierte excepciones en respuestas ProblemDetails en español (400, 404, 409, 500) | `Excepciones` |
| `Controladores/*Controlador.cs` | Endpoints `/api/...` de cada módulo | `Interfaces`, `DTOs` |
| `Program.cs` | Inyección de dependencias, Swagger, CORS, migraciones al iniciar | todos |

## Módulos del frontend (`frontend/src`)

| Módulo | Responsabilidad | Usa |
|---|---|---|
| `modelos/*.ts` | Tipos que reflejan las respuestas de la API | — |
| `servicios/clienteHttp.ts` | Llamadas HTTP a la API y conversión de errores ProblemDetails a mensajes | — |
| `servicios/*Servicio.ts` | Una función por endpoint de cada módulo | `clienteHttp`, `modelos` |
| `utilidades/moneda.ts` | Muestra céntimos como colones (₡) y convierte lo digitado a céntimos | — |
| `utilidades/validacion.ts` | Validaciones de formularios (obligatorios, teléfono de 8 dígitos, correo, rangos) | — |
| `utilidades/estado.ts` | Etiquetas y colores de los estados de pedido y mesa | `modelos` |
| `utilidades/useCarga.ts` | Hook de carga de datos con indicador y error | `clienteHttp` |
| `paginas/PanelPrincipalPagina.tsx` | Indicadores del día, pedidos activos, más vendidos, mesas | `reporteServicio`, `pedidoServicio`, `mesaServicio` |
| `paginas/CategoriaPagina.tsx` | Gestión de categorías | `categoriaServicio` |
| `paginas/ProductoPagina.tsx` | Gestión de productos y precios | `productoServicio`, `categoriaServicio`, `moneda` |
| `paginas/ClientePagina.tsx` | Gestión de clientes | `clienteServicio`, `validacion` |
| `paginas/MesaPagina.tsx` | Gestión de mesas y disponibilidad | `mesaServicio` |
| `paginas/PedidoPagina.tsx` | Historial de pedidos con filtros | `pedidoServicio`, `clienteServicio`, `mesaServicio` |
| `paginas/NuevoPedidoPagina.tsx` | Registro de pedidos | `pedidoServicio`, `productoServicio`, `clienteServicio`, `mesaServicio` |
| `paginas/DetallePedidoPagina.tsx` | Detalle, productos, cantidades y cambio de estado | `pedidoServicio`, `productoServicio`, `clienteServicio` |
| `paginas/ReportePagina.tsx` | Reportes de ventas | `reporteServicio` |

## Dependencias

```text
Validaciones/ReglaNegocio ──┬── CalculadoraPedido ──┬── PedidoServicio ── PedidoControlador ── NuevoPedidoPagina, DetallePedidoPagina
                            │                       └── DatosIniciales
                            ├── ProductoServicio ── ProductoControlador ── ProductoPagina, SelectorProducto
                            └── ValidadorFechaReporte ── ReporteServicio ── ReporteControlador ── ReportePagina, PanelPrincipalPagina
Validaciones/ReglaEstadoPedido ── PedidoServicio (estados, modificar, eliminar, liberar mesa)
Entidades + Configuraciones ── ContextoRestaurante ── (todos los servicios) ── Migraciones
MesaServicio ◄──── PedidoServicio (ocupa y libera mesas al registrar, completar o cancelar)
```

## Procesos

- **Registro de pedido:** validar cliente activo (opcional) → validar mesa activa y sin pedido activo (opcional) → validar que cada producto y su categoría estén activos → copiar el precio actual como precio unitario → subtotal por línea → total → estado Pendiente → mesa Ocupada. Todo en una transacción.
- **Modificación de pedido:** solo Pendiente o EnPreparacion. Agregar producto (si ya existe con las mismas observaciones se suma a la línea), cambiar cantidad (usa el precio unitario guardado), quitar producto (solo Pendiente y conservando al menos uno) → recalcular total.
- **Cambio de estado:** Pendiente → EnPreparacion, Completado o Cancelado; EnPreparacion → Completado o Cancelado. Al completar o cancelar, la mesa queda Disponible.
- **Mesas:** número único; una mesa con pedido activo solo puede estar Ocupada; Inactiva sincroniza EsActivo = falso.
- **Reportes:** solo pedidos Completado, agrupados por FechaPedido; ingresos en céntimos.

Un cambio en el precio de un producto no afecta pedidos existentes (el detalle guarda PrecioUnitario), pero sí los pedidos nuevos y lo que muestra el selector de productos. Un cambio en las reglas de estado del pedido afecta pedidos, mesas (ocupación y liberación), reportes (qué se cuenta como venta) y las acciones disponibles en la pantalla de detalle.
