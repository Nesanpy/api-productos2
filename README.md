# API REST - Productos

API REST desarrollada en VB.NET con ASP.NET Core, organizada en Controller, Service y Repository. Los datos se almacenan en SQL Server con Entity Framework Core.

## Requisitos

- .NET 10 SDK
- SQL Server (instancia `.\SQLEXPRESS`)

## Base de datos

La cadena de conexión está en `ApiProductos/appsettings.json` (`ConnectionStrings:ConexionBD`).

Al iniciar, la aplicación crea la base `ProductosDB` con las tablas `Categorias` y `Productos` y datos de ejemplo (3 categorías y 4 productos). Opcionalmente se puede ejecutar `Database/script.sql` en SQL Server para obtener lo mismo.

Si la base `ProductosDB` ya existía de una versión anterior (sin categorías), hay que eliminarla antes de ejecutar:

```sql
USE master;
DROP DATABASE ProductosDB;
```

## Cómo ejecutar

```bash
cd ApiProductos
dotnet run
```

Swagger: http://localhost:5080/swagger

## Endpoints

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | `/api/productos` | Lista los productos. Filtro opcional: `?nombre=texto` | 200 |
| GET | `/api/productos/{id}` | Obtiene un producto por Id | 200, 404 |
| GET | `/api/producto/categoria/{categoriaId}` | Productos de una categoría. Lista vacía si no tiene productos; 404 si la categoría no existe. También disponible en `/api/productos/categoria/{categoriaId}` | 200, 404 |
| GET | `/api/categorias` | Lista las categorías | 200 |
| POST | `/api/productos` | Crea un producto | 201, 400, 404, 409 |
| PUT | `/api/productos/{id}` | Modifica un producto | 200, 400, 404, 409 |
| DELETE | `/api/productos/{id}` | Elimina un producto | 204, 404 |

## Modelo

| Campo | Regla |
|---|---|
| Nombre | Obligatorio, máximo 100 caracteres, único (sin distinguir mayúsculas) |
| Descripcion | Opcional, máximo 200 caracteres |
| Precio | Mayor que cero |
| Stock | No negativo |
| CategoriaId | Obligatorio y debe existir (404 si no existe) |
| FechaRegistro | Se asigna automáticamente al crear |

## Estructura

```
ApiProductos/
├── Controllers/    Endpoints HTTP
├── Servicios/      Lógica y reglas de negocio
├── Repositories/   Acceso a datos con EF Core
├── Models/         Entidades Producto y Categoria (relación 1:N)
├── DTOs/           Datos de entrada y salida
├── Data/           AppDbContext
├── Middleware/     Manejo global de errores
├── Exceptions/     Excepciones de negocio (404, 409)
└── Program.vb      Inyección de dependencias y pipeline
```

Los errores inesperados se registran en el log y se devuelven como un 500 con mensaje genérico.

## Pruebas rápidas en Swagger

Datos de ejemplo: categoría 1 (2 productos), categoría 2 (2 productos), categoría 3 (sin productos).

| # | Petición | Resultado esperado |
|---|---|---|
| 1 | `GET /api/producto/categoria/2` | 200 con Laptop 14 y Monitor 24 |
| 2 | `GET /api/producto/categoria/1` | 200 con Mouse inalámbrico y Teclado mecánico |
| 3 | `GET /api/producto/categoria/3` | 200 con `[]` |
| 4 | `GET /api/producto/categoria/999` | 404, "No existe una categoría con id 999." |
| 5 | `GET /api/producto/categoria/abc` | 404 (el id debe ser entero) |
| 6 | `POST /api/productos` con `{"nombre":"Auriculares","precio":150000,"stock":12,"categoriaId":3}` y luego repetir el paso 3 | 201; el paso 3 ahora devuelve el producto |
| 7 | `POST /api/productos` con `"categoriaId":999` | 404 |
| 8 | `POST /api/productos` con `"nombre":"AURICULARES"` | 409 |
| 9 | `POST /api/productos` con `{"nombre":"","precio":0,"stock":-1,"categoriaId":0}` | 400 |
| 10 | `PUT /api/productos/{id}` con datos nuevos | 200 |
| 11 | `DELETE /api/productos/{id}` | 204 |
