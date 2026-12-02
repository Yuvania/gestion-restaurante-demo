# Arquitectura

## Visión general

Gestión de Restaurante Demo es un **monolito modular**: un solo backend ASP.NET Core que expone una API REST y un frontend React que la consume. Ambos se ejecutan en la computadora local; la base de datos es un archivo SQLite. No hay microservicios, contenedores ni servicios externos.

```mermaid
flowchart LR
    usuario([Usuario administrativo]) --> navegador

    subgraph navegador[Navegador · http://localhost:5173]
        paginas[Páginas React] --> serviciosFront[servicios/*Servicio.ts]
        serviciosFront --> clienteHttp[clienteHttp.ts]
    end

    clienteHttp -- "HTTP JSON + CORS" --> controladores

    subgraph backend[Backend ASP.NET Core · http://localhost:5080]
        controladores[Controladores] --> interfaces[Interfaces]
        interfaces --> servicios[Servicios]
        servicios --> validaciones[Validaciones y CalculadoraPedido]
        servicios --> contexto[ContextoRestaurante · EF Core]
        manejador[ManejadorExcepcionGlobal] -. ProblemDetails .-> controladores
        swagger[Swagger UI]
    end

    contexto --> sqlite[(restaurante.db · SQLite)]
```

## Capas del backend

| Capa | Carpeta | Responsabilidad |
|---|---|---|
| Presentación | `Controladores/` | Reciben las solicitudes HTTP, validan el formato con los atributos de los DTOs y delegan en los servicios. No contienen reglas de negocio |
| Contratos | `Interfaces/`, `DTOs/` | Interfaces de los servicios (inyección de dependencias) y objetos de solicitud y respuesta |
| Negocio | `Servicios/`, `Validaciones/` | Reglas de negocio, cálculos y transacciones |
| Datos | `Entidades/`, `Configuraciones/`, `Datos/`, `Migraciones/` | Modelo, mapeo explícito a tablas y columnas en español, contexto, migraciones y datos iniciales |
| Transversal | `Excepciones/`, `Enumeraciones/`, `Program.cs` | Manejo centralizado de errores, estados y configuración (Swagger, CORS, inyección de dependencias) |

## Módulos

Cada módulo tiene su controlador, su interfaz, su servicio y sus DTOs. Comparten el contexto de datos.

| Módulo | Controlador | Servicio | Funciones |
|---|---|---|---|
| Categorías | `CategoriaControlador` | `CategoriaServicio` | Registrar, modificar, consultar, activar y desactivar |
| Productos | `ProductoControlador` | `ProductoServicio` | Registrar, modificar, consultar, asociar a categoría, actualizar precio, activar, desactivar y buscar por nombre |
| Clientes | `ClienteControlador` | `ClienteServicio` | Registrar, modificar, consultar, activar y buscar por nombre o teléfono |
| Mesas | `MesaControlador` | `MesaServicio` | Registrar, modificar, configurar capacidad, consultar disponibilidad y administrar estados |
| Pedidos | `PedidoControlador` | `PedidoServicio` | Registrar con cliente y mesa opcionales, agregar productos, modificar cantidades, eliminar productos de pedidos pendientes, calcular totales, cambiar estado, cancelar y consultar historial |
| Reportes | `ReporteControlador` | `ReporteServicio` | Ventas del día, ventas por rango, productos más vendidos, cantidad de pedidos, ingresos totales y resumen del panel |

El módulo de pedidos es el único que modifica datos de otro módulo: ocupa la mesa al registrar un pedido y la libera al completarlo o cancelarlo, dentro de la misma transacción.

## Flujo de una solicitud

```mermaid
sequenceDiagram
    participant F as Frontend
    participant C as PedidoControlador
    participant S as PedidoServicio
    participant R as ReglaEstadoPedido / CalculadoraPedido
    participant D as ContextoRestaurante (SQLite)

    F->>C: POST /api/pedidos (productos y cantidades)
    C->>C: Validación de atributos del DTO (400 si falla)
    C->>S: RegistrarPedidoAsync(solicitud)
    S->>D: BEGIN TRANSACTION
    S->>D: Validar cliente, mesa y productos
    S->>R: CalcularSubtotal / CalcularTotalPedido
    S->>D: INSERT Pedido, DetallePedido; UPDATE Mesa = Ocupada
    S->>D: COMMIT
    S-->>C: PedidoRespuesta
    C-->>F: 201 Created + pedido con totales
```

Si una regla se incumple, el servicio lanza `ExcepcionNegocio` (400), `ExcepcionRecursoNoEncontrado` (404) o `ExcepcionConflicto` (409). La transacción se descarta y `ManejadorExcepcionGlobal` devuelve un `ProblemDetails` con el mensaje en español.

## Frontend

| Carpeta | Contenido |
|---|---|
| `paginas/` | Una página por pantalla (panel, categorías, productos, clientes, mesas, pedidos, nuevo pedido, detalle de pedido, reportes) |
| `componentes/` | Menú lateral, modal, confirmación, notificaciones, indicador de carga, mensajes de error, insignias, selector de productos |
| `servicios/` | Una función por endpoint; `clienteHttp.ts` centraliza `fetch` y los errores |
| `modelos/` | Tipos TypeScript de las respuestas |
| `utilidades/` | Moneda (₡), fechas, validaciones de formularios, etiquetas de estados y hooks |
| `estilos/` | Hoja de estilos global (sin bibliotecas de componentes) |

El frontend **no calcula importes**: muestra subtotales y totales tal como los devuelve el backend. Solo convierte colones a céntimos al capturar precios.

## Decisiones

| Decisión | Motivo |
|---|---|
| .NET 10 (LTS) y EF Core 10 | Versión con soporte a largo plazo vigente; .NET 8 terminó su soporte en noviembre de 2026 |
| Importes como enteros en céntimos | Evita errores de redondeo de punto flotante y cumple el requisito de unidades monetarias mínimas |
| Estados guardados como texto | Legibles al consultar la base y estables si cambia el orden del enumerado |
| `TimeProvider` inyectado | Permite pruebas con fecha fija (ventas del día, datos iniciales) |
| Migraciones aplicadas al iniciar | La aplicación funciona con solo presionar F5; también se pueden aplicar con `dotnet ef database update` |
| Ruta de la base relativa al proyecto | `restaurante.db` se crea en `backend/` sin depender de rutas absolutas |
| Sin bibliotecas de interfaz ni de gráficos | Menos dependencias y más fácil de mantener; el gráfico de ventas es CSS |

## Convenciones de nombres

Todo el código propio está en español y sin tildes en los identificadores (`PedidoServicio`, `RegistrarPedidoAsync`, `listaDetalle`). Los nombres de variables y propiedades de colecciones van en singular con el prefijo `lista` (`ListaProducto`, `listaPedido`).

Excepciones obligatorias por convención de las tecnologías:

- Sufijo `Async` en métodos asíncronos y nombres de métodos del framework (`Configure`, `TryHandleAsync`, `OnModelCreating`).
- Hooks de React con prefijo `use` (`useCarga`, `useNotificacion`, `useConfirmacion`); React exige ese prefijo para aplicar las reglas de los hooks.
- Archivos exigidos por las herramientas: `Program.cs`, `appsettings.json`, `package.json`, `vite.config.ts`, `tsconfig*.json`, `launch.json`, `tasks.json`.
- Atributos de .NET y nombres de paquetes (`[ApiController]`, `[HttpGet]`, `Microsoft.EntityFrameworkCore`).
- Las propiedades JSON de la API usan camelCase (`idPedido`, `listaDetalle`), la convención por defecto de ASP.NET Core.
