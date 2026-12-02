# Reglas de negocio

Cada regla indica dónde se aplica (`archivo · símbolo`) y qué prueba la verifica. Los valores numéricos viven en `backend/Validaciones/ReglaNegocio.cs`; cambiar un valor ahí cambia la validación en todo el backend. Los importes son enteros en céntimos de colón (₡1 = 100).

## Montos y cálculos

| Código | Regla | Dónde se aplica | Prueba |
|---|---|---|---|
| RN-PRO-01 | El precio de un producto debe ser mayor que cero | `Validaciones/ReglaNegocio.cs · PrecioMinimo`; `Servicios/ProductoServicio.cs · ValidarPrecio`; `DTOs/Producto/CrearProductoSolicitud.cs · Precio`; restricción `CK_Producto_Precio` | `CatalogoServicioPruebas · ActualizarPrecio_NoPositivo_LanzaExcepcionNegocio` |
| RN-PED-01 | La cantidad de un producto debe ser mayor que cero (máximo 999 por línea) | `ReglaNegocio.cs · CantidadMinima, CantidadMaxima`; `Servicios/PedidoServicio.cs · ValidarCantidad`; restricción `CK_DetallePedido_Cantidad` | `CalculadoraPedidoPruebas · CalcularSubtotal_CantidadNoPositiva_LanzaExcepcionNegocio` |
| RN-PED-02 | El subtotal es cantidad × precio unitario | `Servicios/CalculadoraPedido.cs · CalcularSubtotal` | `CalculadoraPedidoPruebas · CalcularSubtotal_MultiplicaCantidadPorPrecioUnitario` |
| RN-PED-03 | El total es la suma de los subtotales | `Servicios/CalculadoraPedido.cs · CalcularTotalPedido` | `CalculadoraPedidoPruebas · CalcularTotalPedido_SumaLosSubtotales`; `PedidoServicioPruebas · RegistrarPedido_ConVariosProductos_CalculaSubtotalesYTotal` |
| RN-PED-04 | Todos los cálculos se hacen en el backend; el frontend no envía precios ni totales | `DTOs/Pedido/AgregarDetallePedidoSolicitud.cs` (sin precio); `Servicios/PedidoServicio.cs · CrearDetalle` | `ApiPruebas · RegistrarPedido_ConMultiplesProductos_DevuelveCreadoConTotales` |
| RN-PED-05 | El detalle conserva el precio unitario aunque después cambie el precio del producto | `Servicios/PedidoServicio.cs · CrearDetalle` (copia `Producto.Precio`), `ActualizarDetalleAsync` (usa `PrecioUnitario`) | `PedidoServicioPruebas · ActualizarPrecioProducto_NoCambiaElPrecioUnitarioDelPedido` |

## Productos y categorías

| Código | Regla | Dónde se aplica | Prueba |
|---|---|---|---|
| RN-PED-06 | No se pueden agregar productos inactivos a pedidos nuevos | `Servicios/PedidoServicio.cs · ObtenerProductosValidosAsync` | `PedidoServicioPruebas · RegistrarPedido_ProductoInactivo_LanzaExcepcionNegocio` |
| RN-PED-07 | No se pueden agregar productos de categorías inactivas | `Servicios/PedidoServicio.cs · ObtenerProductosValidosAsync` | `PedidoServicioPruebas · RegistrarPedido_ProductoDeCategoriaInactiva_LanzaExcepcionNegocio` |
| RN-PRO-02 | Un producto nuevo (o que cambia de categoría) debe ir a una categoría activa | `Servicios/ProductoServicio.cs · RegistrarProductoAsync, ActualizarProductoAsync` | `CatalogoServicioPruebas · RegistrarProducto_CategoriaInactiva_LanzaExcepcionNegocio` |
| RN-CAT-01 | El nombre de la categoría es único (sin distinguir mayúsculas) | `Servicios/CategoriaServicio.cs · ValidarNombreDisponibleAsync` | `CatalogoServicioPruebas · RegistrarCategoria_NombreRepetido_LanzaConflicto` |
| RN-PRO-03 | El nombre del producto es único (sin distinguir mayúsculas) | `Servicios/ProductoServicio.cs · ValidarNombreDisponibleAsync` | — |
| RN-CLI-01 | El teléfono del cliente, si se indica, tiene 8 dígitos | `ReglaNegocio.cs · PatronTelefono`; `DTOs/Cliente/CrearClienteSolicitud.cs · Telefono`; `frontend/src/utilidades/validacion.ts · validarTelefono` | `validacion.test.ts · validarTelefono` |
| RN-CLI-02 | Un cliente inactivo no se puede asociar a pedidos nuevos | `Servicios/PedidoServicio.cs · ObtenerClienteValidoAsync` | — |

## Estados del pedido

```mermaid
stateDiagram-v2
    [*] --> Pendiente : registrar pedido
    Pendiente --> EnPreparacion
    Pendiente --> Completado
    Pendiente --> Cancelado
    EnPreparacion --> Completado
    EnPreparacion --> Cancelado
    Completado --> [*]
    Cancelado --> [*]
```

| Código | Regla | Dónde se aplica | Prueba |
|---|---|---|---|
| RN-EST-01 | Estados: Pendiente, EnPreparacion, Completado, Cancelado. Transiciones según el diagrama | `Enumeraciones/EstadoPedido.cs`; `Validaciones/ReglaEstadoPedido.cs · EsTransicionValida` | `ReglaEstadoPedidoPruebas · EsTransicionValida_RespetaElFlujoDeEstados` |
| RN-EST-02 | No se pueden modificar pedidos completados o cancelados | `ReglaEstadoPedido.cs · PermiteModificar`; `PedidoServicio.cs · ObtenerPedidoModificableAsync` | `PedidoServicioPruebas · PedidoCompletado_NoSePuedeModificar` |
| RN-EST-03 | Solo se eliminan productos de pedidos Pendiente | `ReglaEstadoPedido.cs · PermiteEliminarDetalle`; `PedidoServicio.cs · EliminarDetalleAsync` | `PedidoServicioPruebas · EliminarDetalle_PedidoEnPreparacion_LanzaExcepcionNegocio` |
| RN-EST-04 | Un pedido conserva al menos un producto; para anularlo se cancela | `PedidoServicio.cs · EliminarDetalleAsync`, `RegistrarPedidoAsync` | `PedidoServicioPruebas · EliminarDetalle_UltimoProducto_LanzaExcepcionNegocio` |
| RN-EST-05 | Cancelar es cambiar el estado a Cancelado; el pedido no se borra | `PedidoServicio.cs · CambiarEstadoPedidoAsync` | `PedidoServicioPruebas · CambiarEstado_CompletarOCancelar_LiberaLaMesa` |
| RN-EST-06 | Si se agrega un producto que ya está con las mismas observaciones, se suma a esa línea | `PedidoServicio.cs · AgregarDetalleAsync` | `PedidoServicioPruebas · AgregarDetalle_MismoProducto_SumaLaCantidadEnLaMismaLinea` |

## Mesas

| Código | Regla | Dónde se aplica | Prueba |
|---|---|---|---|
| RN-MES-01 | Estados de mesa: Disponible, Ocupada, Inactiva. EsActivo es falso solo si está Inactiva | `Enumeraciones/EstadoMesa.cs`; `Servicios/MesaServicio.cs · CambiarEstadoMesaAsync` | `CatalogoServicioPruebas · CambiarEstadoMesa_Inactiva_SincronizaEsActivo` |
| RN-MES-02 | Una mesa no puede tener más de un pedido activo (Pendiente o EnPreparacion) | `PedidoServicio.cs · ObtenerMesaParaPedidoAsync` | `PedidoServicioPruebas · RegistrarPedido_MesaConPedidoActivo_LanzaConflicto` |
| RN-MES-03 | Al registrar un pedido con mesa, la mesa queda Ocupada | `PedidoServicio.cs · RegistrarPedidoAsync` | `PedidoServicioPruebas · RegistrarPedido_ConMesaDisponible_OcupaLaMesa` |
| RN-MES-04 | Al completar o cancelar un pedido con mesa, la mesa queda Disponible | `ReglaEstadoPedido.cs · LiberaMesa`; `PedidoServicio.cs · CambiarEstadoPedidoAsync` | `PedidoServicioPruebas · CambiarEstado_CompletarOCancelar_LiberaLaMesa`; `ApiPruebas · FlujoPedidoConMesa_OcupaYLiberaLaMesa` |
| RN-MES-05 | Una mesa Inactiva no recibe pedidos | `PedidoServicio.cs · ObtenerMesaParaPedidoAsync` | `PedidoServicioPruebas · RegistrarPedido_MesaInactiva_LanzaExcepcionNegocio` |
| RN-MES-06 | Una mesa con pedido activo solo puede estar Ocupada (no se puede liberar ni inactivar a mano) | `MesaServicio.cs · CambiarEstadoMesaAsync` | `CatalogoServicioPruebas · CambiarEstadoMesa_ConPedidoActivo_LanzaConflicto` |
| RN-MES-07 | El número de mesa es único; la capacidad va de 1 a 30 personas | `MesaServicio.cs · ValidarNumeroDisponibleAsync`; índice `IX_Mesa_NumeroMesa`; `ReglaNegocio.cs · CapacidadMinimaMesa, CapacidadMaximaMesa` | `CatalogoServicioPruebas · RegistrarMesa_NumeroRepetido_LanzaConflicto` |

## Reportes

| Código | Regla | Dónde se aplica | Prueba |
|---|---|---|---|
| RN-REP-01 | Los reportes de ventas solo consideran pedidos Completado | `Servicios/ReporteServicio.cs · ObtenerVentasPorRangoAsync, ObtenerProductosMasVendidosAsync, ObtenerResumenPanelAsync` | `ReporteServicioPruebas · ObtenerVentasPorRango_SoloConsideraPedidosCompletados`, `ObtenerVentas_IgnoraPedidoCanceladoNuevo` |
| RN-REP-02 | Las ventas se agrupan por la fecha del pedido (FechaPedido), no por la fecha en que se completó | `ReporteServicio.cs · ObtenerVentasPorRangoAsync` | `ReporteServicioPruebas · ObtenerVentasDelDia_UsaLaFechaActual` |
| RN-REP-03 | El rango de fechas es válido (fin ≥ inicio) y no supera 366 días | `Validaciones/ValidadorFechaReporte.cs · ObtenerIntervalo`; `ReglaNegocio.cs · DiaMaximoReporte` | `ReporteServicioPruebas · ObtenerVentasPorRango_FechaFinalAnterior_LanzaExcepcionNegocio` |
| RN-REP-04 | Ticket promedio = ingreso total ÷ cantidad de pedidos, redondeado al céntimo | `ReporteServicio.cs · ObtenerVentasPorRangoAsync` | — |
| RN-REP-05 | La cantidad de pedidos por estado sí incluye todos los estados | `ReporteServicio.cs · ObtenerCantidadPedidosAsync` | `ReporteServicioPruebas · ObtenerCantidadPedidos_DevuelveLosCuatroEstados` |

## Historial

| Código | Regla | Dónde se aplica |
|---|---|---|
| RN-HIS-01 | No se eliminan físicamente registros asociados al historial de ventas: categorías, productos y clientes se desactivan; los pedidos se cancelan | No existen endpoints DELETE para esas entidades; llaves foráneas con `DeleteBehavior.Restrict` en `Configuraciones/*Configuracion.cs` |
| RN-HIS-02 | La única eliminación física es quitar una línea de un pedido Pendiente (todavía no es una venta) | `PedidoServicio.cs · EliminarDetalleAsync` |
| RN-TRX-01 | Las operaciones de pedidos se ejecutan en una transacción: si algo falla, no queda nada a medias | `PedidoServicio.cs` (`BeginTransactionAsync` en cada operación que modifica) |
