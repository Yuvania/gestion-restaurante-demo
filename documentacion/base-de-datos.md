# Base de datos

- Motor: **SQLite**, archivo `backend/restaurante.db` (ruta relativa a la carpeta del backend; se configura en `ConnectionStrings:Restaurante` de `appsettings.json`).
- Se crea con las migraciones de Entity Framework Core (`backend/Migraciones/`, migración `CreacionInicial`).
- Los nombres de tablas y columnas se configuran explícitamente en `backend/Configuraciones/*Configuracion.cs`.
- Los importes son **enteros en céntimos de colón** (₡1 = 100). Ejemplo: `Precio = 350000` equivale a ₡3 500,00.
- Las fechas se guardan como texto ISO 8601 en hora local del servidor (así las almacena SQLite).
- Los booleanos se guardan como `INTEGER` (0 o 1) y los estados como texto (`Pendiente`, `Disponible`...).

## Diagrama entidad-relación

```mermaid
erDiagram
    Categoria ||--o{ Producto : "agrupa"
    Producto ||--o{ DetallePedido : "se vende en"
    Cliente |o--o{ Pedido : "realiza (opcional)"
    Mesa |o--o{ Pedido : "recibe (opcional)"
    Pedido ||--|{ DetallePedido : "contiene"

    Categoria {
        INTEGER IdCategoria PK
        TEXT Nombre "obligatorio, 100"
        TEXT Descripcion "250"
        INTEGER EsActivo
        TEXT FechaCreacion
        TEXT FechaModificacion "nullable"
    }
    Producto {
        INTEGER IdProducto PK
        INTEGER IdCategoria FK
        TEXT Nombre "obligatorio, 100"
        TEXT Descripcion "250"
        INTEGER Precio "céntimos, mayor que 0"
        INTEGER EsActivo
        TEXT FechaCreacion
        TEXT FechaModificacion "nullable"
    }
    Cliente {
        INTEGER IdCliente PK
        TEXT Nombre "obligatorio, 100"
        TEXT PrimerApellido "100"
        TEXT SegundoApellido "100"
        TEXT Telefono "20"
        TEXT CorreoElectronico "150"
        INTEGER EsActivo
        TEXT FechaCreacion
        TEXT FechaModificacion "nullable"
    }
    Mesa {
        INTEGER IdMesa PK
        INTEGER NumeroMesa "único"
        INTEGER Capacidad "mayor que 0"
        TEXT Estado "Disponible, Ocupada, Inactiva"
        INTEGER EsActivo
        TEXT FechaCreacion
    }
    Pedido {
        INTEGER IdPedido PK
        INTEGER IdCliente FK "nullable"
        INTEGER IdMesa FK "nullable"
        TEXT FechaPedido
        TEXT Estado "Pendiente, EnPreparacion, Completado, Cancelado"
        INTEGER Total "céntimos"
        TEXT Observaciones "500"
        TEXT FechaModificacion "nullable"
    }
    DetallePedido {
        INTEGER IdDetallePedido PK
        INTEGER IdPedido FK
        INTEGER IdProducto FK
        INTEGER Cantidad "mayor que 0"
        INTEGER PrecioUnitario "céntimos"
        INTEGER Subtotal "céntimos"
        TEXT Observaciones "250"
    }
```

## Relaciones

| Relación | Cardinalidad | Llave foránea | Al eliminar |
|---|---|---|---|
| Categoria → Producto | Una categoría tiene muchos productos | `Producto.IdCategoria` (`FK_Producto_Categoria`) | Restringido |
| Cliente → Pedido | Un cliente tiene muchos pedidos; el pedido puede no tener cliente | `Pedido.IdCliente` (`FK_Pedido_Cliente`) | Restringido |
| Mesa → Pedido | Una mesa tiene muchos pedidos a lo largo del tiempo; el pedido puede no tener mesa | `Pedido.IdMesa` (`FK_Pedido_Mesa`) | Restringido |
| Pedido → DetallePedido | Un pedido tiene muchos detalles | `DetallePedido.IdPedido` (`FK_DetallePedido_Pedido`) | Cascada (solo aplica al quitar una línea de un pedido Pendiente) |
| Producto → DetallePedido | Un producto aparece en muchos detalles | `DetallePedido.IdProducto` (`FK_DetallePedido_Producto`) | Restringido |

Las relaciones restringidas impiden borrar físicamente registros que forman parte del historial de ventas. La aplicación no expone ninguna operación para eliminar categorías, productos, clientes, mesas ni pedidos: se desactivan o se cancelan.

## Diccionario de datos

### Categoria

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| IdCategoria | INTEGER | No | Llave primaria autoincremental |
| Nombre | TEXT(100) | No | Nombre de la categoría. Único sin distinguir mayúsculas (validado en el servicio) |
| Descripcion | TEXT(250) | Sí | Descripción |
| EsActivo | INTEGER (booleano) | No | 1 = activa. Los productos de una categoría inactiva no se pueden agregar a pedidos |
| FechaCreacion | TEXT (fecha y hora) | No | Fecha de registro |
| FechaModificacion | TEXT (fecha y hora) | Sí | Última modificación |

Índices: `IX_Categoria_Nombre`.

### Producto

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| IdProducto | INTEGER | No | Llave primaria autoincremental |
| IdCategoria | INTEGER | No | Categoría del producto (FK a Categoria) |
| Nombre | TEXT(100) | No | Nombre. Único sin distinguir mayúsculas (validado en el servicio) |
| Descripcion | TEXT(250) | Sí | Descripción |
| Precio | INTEGER | No | Precio vigente en céntimos. Restricción `CK_Producto_Precio`: mayor que 0 |
| EsActivo | INTEGER (booleano) | No | 1 = activo. Un producto inactivo no se puede agregar a pedidos nuevos |
| FechaCreacion | TEXT (fecha y hora) | No | Fecha de registro |
| FechaModificacion | TEXT (fecha y hora) | Sí | Última modificación (incluye cambios de precio) |

Índices: `IX_Producto_Nombre`, `IX_Producto_IdCategoria`.

### Cliente

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| IdCliente | INTEGER | No | Llave primaria autoincremental |
| Nombre | TEXT(100) | No | Nombre |
| PrimerApellido | TEXT(100) | Sí | Primer apellido |
| SegundoApellido | TEXT(100) | Sí | Segundo apellido |
| Telefono | TEXT(20) | Sí | Teléfono de 8 dígitos sin guiones (validado en la solicitud) |
| CorreoElectronico | TEXT(150) | Sí | Correo en minúsculas |
| EsActivo | INTEGER (booleano) | No | 1 = activo. Un cliente inactivo no se puede asociar a pedidos nuevos |
| FechaCreacion | TEXT (fecha y hora) | No | Fecha de registro |
| FechaModificacion | TEXT (fecha y hora) | Sí | Última modificación |

Índices: `IX_Cliente_Nombre`, `IX_Cliente_Telefono`.

### Mesa

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| IdMesa | INTEGER | No | Llave primaria autoincremental |
| NumeroMesa | INTEGER | No | Número visible de la mesa. Único (`IX_Mesa_NumeroMesa`) |
| Capacidad | INTEGER | No | Cantidad de personas. Restricción `CK_Mesa_Capacidad`: mayor que 0 (la API acepta de 1 a 30) |
| Estado | TEXT(20) | No | `Disponible`, `Ocupada` o `Inactiva` |
| EsActivo | INTEGER (booleano) | No | Sincronizado con el estado: 0 solo cuando la mesa está `Inactiva` |
| FechaCreacion | TEXT (fecha y hora) | No | Fecha de registro |

### Pedido

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| IdPedido | INTEGER | No | Llave primaria autoincremental |
| IdCliente | INTEGER | Sí | Cliente (opcional, FK a Cliente) |
| IdMesa | INTEGER | Sí | Mesa (opcional, FK a Mesa). Sin mesa = para llevar |
| FechaPedido | TEXT (fecha y hora) | No | Fecha de registro. Es la fecha que usan los reportes |
| Estado | TEXT(20) | No | `Pendiente`, `EnPreparacion`, `Completado` o `Cancelado` |
| Total | INTEGER | No | Suma de los subtotales, en céntimos. Restricción `CK_Pedido_Total`: mayor o igual a 0 |
| Observaciones | TEXT(500) | Sí | Notas generales |
| FechaModificacion | TEXT (fecha y hora) | Sí | Último cambio de productos, datos o estado |

Índices: `IX_Pedido_IdCliente`, `IX_Pedido_IdMesa`, `IX_Pedido_FechaPedido`, `IX_Pedido_Estado`.

### DetallePedido

| Columna | Tipo | Nulo | Descripción |
|---|---|---|---|
| IdDetallePedido | INTEGER | No | Llave primaria autoincremental |
| IdPedido | INTEGER | No | Pedido (FK a Pedido) |
| IdProducto | INTEGER | No | Producto (FK a Producto) |
| Cantidad | INTEGER | No | Restricción `CK_DetallePedido_Cantidad`: mayor que 0 (la API acepta hasta 999) |
| PrecioUnitario | INTEGER | No | Precio del producto al agregarlo, en céntimos. No cambia si luego cambia el precio. Restricción `CK_DetallePedido_PrecioUnitario`: mayor que 0 |
| Subtotal | INTEGER | No | Cantidad × PrecioUnitario, en céntimos |
| Observaciones | TEXT(250) | Sí | Indicaciones de la línea (por ejemplo «sin cebolla») |

Índices: `IX_DetallePedido_IdPedido`, `IX_DetallePedido_IdProducto`.

## Datos iniciales

`backend/Datos/DatosIniciales.cs` carga datos ficticios solo si la base no tiene categorías ni pedidos, así que no se duplican al reiniciar:

| Tabla | Cantidad | Detalle |
|---|---|---|
| Categoria | 5 | Entradas, Platos fuertes, Comida típica, Bebidas, Postres |
| Producto | 20 | 4 por categoría; «Queque seco» está inactivo |
| Cliente | 10 | Teléfonos 8800-1001 a 8800-1010, correos `@correo.test` |
| Mesa | 8 | Capacidades de 2 a 8; la mesa 8 está Inactiva; las mesas 3, 5 y 6 quedan Ocupadas por pedidos activos |
| Pedido | 15 | 10 Completado, 2 Cancelado, 1 EnPreparacion y 2 Pendiente, distribuidos en los últimos 7 días (3 completados el día de la carga) |
| DetallePedido | 35 | Un detalle del primer pedido guarda un precio histórico distinto al actual para mostrar la regla del precio unitario |

Las fechas se calculan a partir del momento de la carga. Para volver a ver «ventas del día», reinicie la base (tarea **Reiniciar base de datos**).

## Comandos

```powershell
dotnet tool restore                                          # instala dotnet-ef
dotnet ef database update --project backend                  # crea o actualiza restaurante.db
dotnet ef database drop --force --project backend            # elimina la base
dotnet ef migrations add NombreMigracion --project backend --output-dir Migraciones   # nueva migración
```
