# WebApiAutos_YankelMartinez_20251900146

## Descripción
Web API REST para gestión de Autos y Categorías usando ASP.NET Core con base de datos SQL Server en Azure.

## Tecnologías
- ASP.NET Core .NET 10
- Entity Framework Core
- SQL Server (Azure)
- Patrón Repository
- Application Services
- Domain Services

## Endpoints

### Autos
- GET /api/Autos - Obtener todos los autos
- GET /api/Autos/{id} - Obtener auto por ID
- POST /api/Autos - Agregar nuevo auto
- PUT /api/Autos - Actualizar auto
- DELETE /api/Autos/{id} - Eliminar auto

### Categorías
- GET /api/Categorias - Obtener todas las categorías
- POST /api/Categorias - Agregar nueva categoría

## Base de datos
Ejecutar el archivo script.sql para crear las tablas necesarias.
