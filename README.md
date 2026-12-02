# Gestión de Restaurante Demo

Sistema ficticio de gestión de restaurante: categorías, productos, clientes, mesas, pedidos y reportes de ventas. Es el **segundo sistema de ejemplo** que revisa el **Asesor Técnico** del proyecto [asistente-multiagente-historias-usuario](https://github.com/Yuvania/asistente-multiagente-historias-usuario), junto con [sistema-matricula-demo](https://github.com/Yuvania/sistema-matricula-demo). Sirve para comprobar que el asistente es **multisistema**: que cada historia de usuario se analiza contra el código y las reglas del sistema al que pertenece.

Todos los datos son inventados. La base de datos es un archivo SQLite local (`restaurante.db`); no hay servicios externos, integraciones, autenticación ni datos personales reales.

## Estructura

| Carpeta | Contenido |
|---|---|
| `backend/` | API REST en C# con ASP.NET Core 10, Entity Framework Core 10 y SQLite. Monolito modular |
| `frontend/` | Interfaz administrativa: React 19 + TypeScript + Vite 8 |
| `pruebas/GestionRestaurante.Pruebas/` | Pruebas unitarias y de integración del backend (xUnit) |
| `pruebas/frontend/` | Pruebas de las utilidades del frontend (Vitest) |
| `documentacion/` | Arquitectura, base de datos, endpoints y reglas de negocio |
| `mapa_dependencias.md` | Módulos, dependencias y procesos: el punto de partida del Asesor Técnico |
| `.vscode/` | Configuraciones de ejecución, depuración y tareas |

Dentro de `backend/`: `Controladores/`, `Servicios/`, `Interfaces/`, `Entidades/`, `DTOs/`, `Datos/`, `Configuraciones/`, `Migraciones/`, `Validaciones/`, `Excepciones/` y `Enumeraciones/`.
Dentro de `frontend/src/`: `componentes/`, `paginas/`, `servicios/`, `modelos/`, `utilidades/` y `estilos/`.

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) (LTS).
- [Node.js](https://nodejs.org) 20.19 o superior (recomendado 22 LTS).
- Visual Studio Code con la extensión **C# Dev Kit** (VS Code la sugiere al abrir la carpeta).

No hace falta instalar un servidor de bases de datos: SQLite viene incluido en el paquete de Entity Framework Core.

## Levantarlo en local (Visual Studio Code, Windows)

1. Clona el repositorio y ábrelo en VS Code (**Archivo › Abrir carpeta**).
2. Instala todo una sola vez: **Terminal › Ejecutar tarea… › Instalar todo (primera vez)**.
   Equivale a estos comandos, desde la carpeta raíz:

   ```powershell
   dotnet restore GestionRestaurante.sln
   dotnet tool restore
   cd frontend
   npm install
   cd ..
   ```

3. Presiona **F5** y elige **Aplicación completa (backend + frontend)**, o ejecuta la tarea **Ejecutar aplicación completa**.
4. Se abren dos direcciones:
   - Frontend: http://localhost:5173
   - API y Swagger: http://localhost:5080/swagger

La primera vez que arranca, el backend crea `backend/restaurante.db`, aplica las migraciones y carga los datos de prueba. Al reiniciar no los duplica.

### Comandos equivalentes en una terminal

```powershell
# Aplicar migraciones (opcional: el backend también las aplica al iniciar)
dotnet ef database update --project backend

# Backend en http://localhost:5080
dotnet run --project backend --launch-profile http

# Frontend en http://localhost:5173 (en otra terminal)
cd frontend
npm run dev
```

Para empezar con datos limpios: tarea **Reiniciar base de datos** (o `dotnet ef database drop --force --project backend`) y vuelve a iniciar el backend.

## Pruebas

```powershell
dotnet test GestionRestaurante.sln   # 68 pruebas del backend (unitarias + integración)
cd frontend
npm test                             # 26 pruebas del frontend
```

También están las tareas **Pruebas del backend** y **Pruebas del frontend**. Las pruebas del backend usan SQLite en memoria o un archivo temporal, nunca `restaurante.db`.

Otros comandos, dentro de `frontend/`:

- `npm run build`: revisa los tipos y genera la versión de producción en `frontend/dist`.
- `npm run lint`: revisa el código con oxlint.

## Pantallas

| Ruta | Pantalla |
|---|---|
| `/` | Panel principal: ventas del día, pedidos activos, más vendidos de la semana y estado de las mesas |
| `/pedidos` | Historial con filtros por estado, fechas, cliente y mesa |
| `/pedidos/nuevo` | Registro de un pedido con varios productos, cliente y mesa opcionales |
| `/pedidos/:id` | Detalle: agregar productos, cambiar cantidades, quitar productos (solo Pendiente), cambiar estado |
| `/mesas` | Mesas por estado, consulta de disponibilidad por cantidad de personas, cambio de estado |
| `/productos` | Búsqueda por nombre, filtros por categoría y estado, actualización de precio, activar/desactivar |
| `/categorias` | Registro, modificación, búsqueda y activación de categorías |
| `/clientes` | Búsqueda por nombre o teléfono, registro y modificación |
| `/reportes` | Ventas del día o por rango, gráfico diario, productos más vendidos y pedidos por estado |

Los importes se muestran en colones costarricenses con el símbolo **₡** (por ejemplo ₡3 500,00).

## Reglas de negocio

Los valores están en `backend/Validaciones/ReglaNegocio.cs` y las transiciones de estado en `backend/Validaciones/ReglaEstadoPedido.cs`. El detalle completo está en [documentacion/reglas-de-negocio.md](documentacion/reglas-de-negocio.md).

- Los importes se guardan como **enteros en céntimos** (₡1 = 100). El precio de un producto y la cantidad deben ser **mayores que cero**.
- **Subtotal = cantidad × precio unitario**; **total = suma de subtotales**. Todos los cálculos los hace el backend.
- El detalle del pedido **conserva el precio unitario** aunque después cambie el precio del producto.
- No se pueden agregar productos **inactivos** ni de **categorías inactivas**.
- Estados del pedido: **Pendiente → EnPreparacion → Completado**, y **Cancelado** desde cualquiera de los dos primeros. Completado y Cancelado no se modifican.
- Solo se eliminan productos de pedidos **Pendiente**.
- Una mesa no puede tener **más de un pedido activo**. Al completar o cancelar, la mesa queda **Disponible**.
- Los reportes de ventas **solo cuentan pedidos Completado**.
- No se eliminan registros del historial: categorías, productos y clientes se desactivan.

## Documentación

- [Arquitectura](documentacion/arquitectura.md): diagrama, módulos y decisiones.
- [Base de datos](documentacion/base-de-datos.md): diagrama entidad-relación y diccionario de datos.
- [Endpoints](documentacion/endpoints.md): rutas, ejemplos de solicitudes y respuestas.
- [Reglas de negocio](documentacion/reglas-de-negocio.md): cada regla con el archivo y el método donde vive.

## Autoría

Elaborado por Yuvania Castillo para el curso de Inteligencia Artificial de Cenfotec.
