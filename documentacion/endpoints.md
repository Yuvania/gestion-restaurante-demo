# Endpoints de la API

- URL base local: `http://localhost:5080`
- Documentación interactiva: `http://localhost:5080/swagger` (OpenAPI en `/swagger/v1/swagger.json`)
- Formato: JSON con propiedades en camelCase. Los estados viajan como texto (`"Pendiente"`, `"Disponible"`).
- **Importes en céntimos de colón**: `precio: 350000` = ₡3 500,00.
- Fechas de filtros y reportes en formato `aaaa-mm-dd`.
- CORS habilitado para `http://localhost:5173` (frontend de Vite). Se configura en `appsettings.json` › `Cors:OrigenesPermitidos`.

## Resumen

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/categorias?nombre=&esActivo=` | Consultar categorías (filtro por nombre y estado) |
| GET | `/api/categorias/{id}` | Consultar una categoría |
| POST | `/api/categorias` | Registrar categoría |
| PUT | `/api/categorias/{id}` | Modificar categoría |
| PATCH | `/api/categorias/{id}/estado` | Activar o desactivar categoría |
| GET | `/api/productos?nombre=&idCategoria=&esActivo=` | Consultar y buscar productos por nombre |
| GET | `/api/productos/{id}` | Consultar un producto |
| POST | `/api/productos` | Registrar producto |
| PUT | `/api/productos/{id}` | Modificar producto (incluye categoría y precio) |
| PATCH | `/api/productos/{id}/precio` | Actualizar solo el precio |
| PATCH | `/api/productos/{id}/estado` | Activar o desactivar producto |
| GET | `/api/clientes?busqueda=&esActivo=` | Consultar clientes; `busqueda` filtra por nombre, apellidos o teléfono |
| GET | `/api/clientes/{id}` | Consultar un cliente |
| POST | `/api/clientes` | Registrar cliente |
| PUT | `/api/clientes/{id}` | Modificar cliente |
| PATCH | `/api/clientes/{id}/estado` | Activar o desactivar cliente |
| GET | `/api/mesas?estado=` | Consultar mesas (filtro por estado) |
| GET | `/api/mesas/disponibles?capacidadMinima=` | Consultar disponibilidad |
| GET | `/api/mesas/{id}` | Consultar una mesa |
| POST | `/api/mesas` | Registrar mesa |
| PUT | `/api/mesas/{id}` | Modificar número y capacidad |
| PATCH | `/api/mesas/{id}/estado` | Cambiar estado (Disponible, Ocupada, Inactiva) |
| GET | `/api/pedidos?estado=&fechaInicio=&fechaFin=&idCliente=&idMesa=` | Historial de pedidos |
| GET | `/api/pedidos/{id}` | Consultar un pedido con sus productos |
| POST | `/api/pedidos` | Registrar pedido con uno o más productos |
| PUT | `/api/pedidos/{id}` | Modificar cliente y observaciones |
| POST | `/api/pedidos/{id}/detalles` | Agregar un producto |
| PUT | `/api/pedidos/{id}/detalles/{idDetalle}` | Modificar cantidad |
| DELETE | `/api/pedidos/{id}/detalles/{idDetalle}` | Eliminar un producto (solo pedidos Pendiente) |
| PATCH | `/api/pedidos/{id}/estado` | Cambiar estado; `Cancelado` cancela el pedido |
| GET | `/api/reportes/ventas?fechaInicio=&fechaFin=` | Ventas por rango (sin fechas: ventas del día) |
| GET | `/api/reportes/ventas-del-dia` | Ventas del día |
| GET | `/api/reportes/productos-mas-vendidos?fechaInicio=&fechaFin=&cantidad=10` | Productos más vendidos |
| GET | `/api/reportes/cantidad-pedidos?fechaInicio=&fechaFin=` | Cantidad de pedidos por estado |
| GET | `/api/reportes/resumen` | Indicadores del panel principal |

## Códigos de respuesta y errores

| Código | Cuándo | Cuerpo |
|---|---|---|
| 200 | Consulta o modificación correcta | El recurso |
| 201 | Registro correcto | El recurso creado y el encabezado `Location` |
| 400 | Datos inválidos o regla de negocio incumplida | `ValidationProblemDetails` o `ProblemDetails` |
| 404 | El registro no existe | `ProblemDetails` |
| 409 | Conflicto con el estado actual (nombre o número repetido, mesa con pedido activo) | `ProblemDetails` |
| 500 | Error inesperado (se registra en el log del servidor) | `ProblemDetails` |

Validación de datos (400):

```http
POST /api/mesas
Content-Type: application/json

{ "numeroMesa": 0, "capacidad": 40 }
```

```json
{
  "title": "La solicitud contiene datos inválidos.",
  "status": 400,
  "instance": "/api/mesas",
  "errors": {
    "Capacidad": ["La capacidad debe estar entre 1 y 30 personas."],
    "NumeroMesa": ["El número de mesa debe estar entre 1 y 999."]
  }
}
```

Regla de negocio (409):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflicto con el estado actual",
  "status": 409,
  "detail": "La mesa 2 ya tiene el pedido #16 activo. Una mesa no puede tener más de un pedido activo.",
  "instance": "/api/pedidos"
}
```

No encontrado (404):

```json
{
  "title": "Recurso no encontrado",
  "status": 404,
  "detail": "No se encontró la categoría con el identificador 999.",
  "instance": "/api/categorias/999"
}
```

## Categorías

`GET /api/categorias/1`

```json
{
  "idCategoria": 1,
  "nombre": "Entradas",
  "descripcion": "Bocas y platos para compartir",
  "esActivo": true,
  "fechaCreacion": "2026-11-02T09:03:24.4985219",
  "fechaModificacion": null,
  "cantidadProducto": 4
}
```

`POST /api/categorias`

```json
{ "nombre": "Mariscos", "descripcion": "Platos del Pacífico" }
```

`PATCH /api/categorias/5/estado`

```json
{ "esActivo": false }
```

## Productos

`POST /api/productos` (precio ₡1 800,00)

```json
{
  "idCategoria": 4,
  "nombre": "Limonada con hierbabuena",
  "descripcion": "Limonada natural",
  "precio": 180000
}
```

Respuesta `201 Created`:

```json
{
  "idProducto": 21,
  "idCategoria": 4,
  "nombreCategoria": "Bebidas",
  "categoriaEsActiva": true,
  "nombre": "Limonada con hierbabuena",
  "descripcion": "Limonada natural",
  "precio": 180000,
  "esActivo": true,
  "disponibleParaPedido": true,
  "fechaCreacion": "2026-12-02T09:03:34.1243464",
  "fechaModificacion": null
}
```

`PATCH /api/productos/9/precio` (₡6 000,00; los pedidos existentes conservan su precio)

```json
{ "precio": 600000 }
```

`GET /api/productos?nombre=casado` devuelve «Casado con bistec» y «Casado con pollo».

## Clientes

`GET /api/clientes?busqueda=8800-1003` (los guiones se ignoran al buscar por teléfono)

```json
[
  {
    "idCliente": 3,
    "nombre": "María",
    "primerApellido": "Vargas",
    "segundoApellido": "Castro",
    "nombreCompleto": "María Vargas Castro",
    "telefono": "88001003",
    "correoElectronico": "cliente03@correo.test",
    "esActivo": true,
    "fechaCreacion": "2026-11-02T09:03:24.4985219",
    "fechaModificacion": null,
    "cantidadPedido": 2
  }
]
```

`POST /api/clientes`

```json
{
  "nombre": "Lucía",
  "primerApellido": "Mena",
  "segundoApellido": null,
  "telefono": "87001234",
  "correoElectronico": "lucia@correo.test"
}
```

## Mesas

`GET /api/mesas/disponibles?capacidadMinima=4`

```json
[
  {
    "idMesa": 4,
    "numeroMesa": 4,
    "capacidad": 4,
    "estado": "Disponible",
    "esActivo": true,
    "fechaCreacion": "2026-11-02T09:03:24.4985219",
    "idPedidoActivo": null
  }
]
```

`PATCH /api/mesas/7/estado`

```json
{ "estado": "Inactiva" }
```

Si la mesa tiene un pedido activo, solo puede estar `Ocupada`; cualquier otro estado devuelve 409.

## Pedidos

`POST /api/pedidos`

```json
{
  "idCliente": 3,
  "idMesa": 2,
  "observaciones": "Sin hielo",
  "listaDetalle": [
    { "idProducto": 9, "cantidad": 2 },
    { "idProducto": 13, "cantidad": 2, "observaciones": "Uno en leche" }
  ]
}
```

Respuesta `201 Created` (subtotales y total calculados por el backend):

```json
{
  "idPedido": 16,
  "idCliente": 3,
  "nombreCliente": "María Vargas Castro",
  "idMesa": 2,
  "numeroMesa": 2,
  "fechaPedido": "2026-12-02T09:03:34.2033251",
  "estado": "Pendiente",
  "total": 1400000,
  "observaciones": "Sin hielo",
  "fechaModificacion": null,
  "cantidadProducto": 4,
  "listaDetalle": [
    {
      "idDetallePedido": 36,
      "idProducto": 9,
      "nombreProducto": "Casado con bistec",
      "cantidad": 2,
      "precioUnitario": 550000,
      "subtotal": 1100000,
      "observaciones": null
    },
    {
      "idDetallePedido": 37,
      "idProducto": 13,
      "nombreProducto": "Fresco natural de cas",
      "cantidad": 2,
      "precioUnitario": 150000,
      "subtotal": 300000,
      "observaciones": "Uno en leche"
    }
  ],
  "listaEstadoSiguiente": ["EnPreparacion", "Completado", "Cancelado"],
  "permiteModificar": true,
  "permiteEliminarDetalle": true
}
```

`POST /api/pedidos/16/detalles`

```json
{ "idProducto": 14, "cantidad": 1, "observaciones": null }
```

`PUT /api/pedidos/16/detalles/36`

```json
{ "cantidad": 3, "observaciones": null }
```

`DELETE /api/pedidos/16/detalles/37` → devuelve el pedido actualizado. Solo en estado `Pendiente` y si queda al menos un producto.

`PATCH /api/pedidos/16/estado`

```json
{ "estado": "EnPreparacion" }
```

Respuesta: el pedido con `"estado": "EnPreparacion"`, `"listaEstadoSiguiente": ["Completado", "Cancelado"]`, `"permiteModificar": true` y `"permiteEliminarDetalle": false`.

Para cancelar un pedido: `{ "estado": "Cancelado" }`. Completar o cancelar deja la mesa `Disponible`.

`GET /api/pedidos?estado=Completado&fechaInicio=2026-11-30&fechaFin=2026-12-02` devuelve el historial filtrado (sin las líneas), del más reciente al más antiguo.

## Reportes

`GET /api/reportes/ventas?fechaInicio=2026-11-30&fechaFin=2026-12-02`

```json
{
  "fechaInicio": "2026-11-30",
  "fechaFin": "2026-12-02",
  "cantidadPedido": 5,
  "ingresoTotal": 5910000,
  "ticketPromedio": 1182000,
  "cantidadProductoVendido": 19,
  "listaVentaDiaria": [
    { "fecha": "2026-11-30", "cantidadPedido": 1, "ingresoTotal": 1140000 },
    { "fecha": "2026-12-01", "cantidadPedido": 1, "ingresoTotal": 1640000 },
    { "fecha": "2026-12-02", "cantidadPedido": 3, "ingresoTotal": 3130000 }
  ]
}
```

`GET /api/reportes/productos-mas-vendidos?cantidad=2`

```json
[
  { "idProducto": 13, "nombreProducto": "Fresco natural de cas", "nombreCategoria": "Bebidas", "cantidadVendida": 6, "ingresoTotal": 900000 },
  { "idProducto": 14, "nombreProducto": "Café chorreado", "nombreCategoria": "Bebidas", "cantidadVendida": 5, "ingresoTotal": 600000 }
]
```

`GET /api/reportes/cantidad-pedidos?fechaInicio=2026-11-01&fechaFin=2026-12-02`

```json
{
  "fechaInicio": "2026-11-01",
  "fechaFin": "2026-12-02",
  "cantidadTotal": 15,
  "listaPorEstado": [
    { "estado": "Pendiente", "cantidadPedido": 2 },
    { "estado": "EnPreparacion", "cantidadPedido": 1 },
    { "estado": "Completado", "cantidadPedido": 10 },
    { "estado": "Cancelado", "cantidadPedido": 2 }
  ]
}
```

`GET /api/reportes/resumen`

```json
{
  "fecha": "2026-12-02",
  "ventaDelDia": 3130000,
  "cantidadPedidoCompletadoDelDia": 3,
  "cantidadPedidoActivo": 3,
  "cantidadMesaDisponible": 4,
  "cantidadMesaOcupada": 3,
  "cantidadProductoActivo": 19,
  "cantidadCliente": 10
}
```

Reglas de los reportes: solo cuentan pedidos `Completado`; se agrupan por `FechaPedido`; el rango máximo es de 366 días; la fecha final no puede ser anterior a la inicial.
