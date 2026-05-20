# CLAUDE.md — Guía maestra del proyecto

Este archivo es el punto de entrada para Claude Code. Léelo siempre primero antes de ejecutar cualquier tarea sobre este proyecto.

## Sobre este proyecto

Aplicación web de **gestión de clientes y pedidos** desarrollada como prueba técnica. Permite autenticación con JWT, CRUD de clientes y pedidos, y un dashboard de estadísticas.

- **Backend**: .NET 9 (un solo proyecto en capas — Clean Architecture)
- **Frontend**: Angular 21 + Angular Material
- **Base de datos**: SQL Server 2022 (Docker)
- **Containerización**: Docker / Docker Compose

## Cómo está organizada la documentación

Los documentos están numerados por orden de ejecución. Lee los que apliquen a la tarea actual antes de codear.

| Archivo | Propósito | Cuándo leerlo |
|---|---|---|
| `00-project-overview.md` | Requisitos, supuestos, decisiones macro | Siempre, antes de cualquier tarea |
| `01-environment-setup.md` | Herramientas, versiones, instalación | Antes de instalar dependencias |
| `02-database-setup.md` | SQL Server en Docker, conexión | Antes de tocar la BD |
| `03-backend-architecture.md` | Estructura del backend en capas | Antes de crear/modificar proyectos .NET |
| `04-backend-domain-schema.md` | Entidades, EF Core, migrations | Antes de tocar el modelo de datos |
| `05-backend-auth-module.md` | Auth con JWT (pendiente) | Al implementar auth |
| `06-backend-customers-module.md` | CRUD de clientes (pendiente) | Al implementar clientes |
| `07-backend-orders-module.md` | CRUD de pedidos (pendiente) | Al implementar pedidos |
| `08-backend-dashboard-module.md` | Endpoint de estadísticas (pendiente) | Al implementar dashboard |
| `09-backend-testing.md` | Unit + integration tests (pendiente) | Al escribir tests |
| `10-frontend-architecture.md` | Estructura Angular | Antes de crear/modificar el frontend |
| `11-frontend-auth-feature.md` | Login, register, guards (pendiente) | Al implementar auth UI |
| `12-frontend-customers-feature.md` | UI clientes (pendiente) | Al implementar UI clientes |
| `13-frontend-orders-feature.md` | UI pedidos (pendiente) | Al implementar UI pedidos |
| `14-frontend-dashboard-feature.md` | Gráficas (pendiente) | Al implementar dashboard UI |
| `15-docker-compose.md` | Orquestación completa (pendiente) | Al containerizar |
| `16-conventions.md` | Convenciones de código y git (pendiente) | Siempre que dudes del estilo |

## Reglas globales que debes seguir SIEMPRE

1. **Idioma**: instrucciones, comentarios de TODO y commits en español. Identificadores (variables, clases, métodos, archivos) en inglés. Mensajes de log en inglés.
2. **Arquitectura**: respeta la regla de dependencia de Clean Architecture. Las capas exteriores dependen de las interiores, nunca al revés (`API → Infrastructure → Application → Domain`).
3. **No metas lógica de negocio en controllers**. Los controllers delegan a use cases / handlers en la capa Application.
4. **DTOs siempre**: nunca expongas entidades de Domain directamente en endpoints. Mapea a DTOs.
5. **Async/await**: todo lo que toque BD o I/O debe ser async. Usa `CancellationToken` en las firmas.
6. **Nullable reference types habilitado**: el proyecto trabaja con `<Nullable>enable</Nullable>`. Sé explícito con `?` cuando algo puede ser null.
7. **Sin secretos hardcoded**: connection strings, JWT secrets y similares van en `appsettings.Development.json` (que NO se sube a git) o variables de entorno.
8. **Tests**: cada use case crítico debe tener al menos un test unitario. Cada endpoint principal, un test de integración.
9. **Antes de crear archivos nuevos**: revisa la estructura definida en el `.md` correspondiente y respétala.
10. **Antes de instalar paquetes NuGet o npm**: verifica las versiones permitidas en el `.md` correspondiente.

## Stack y versiones canónicas

- **.NET SDK**: 9.0.x
- **Node.js**: 20 LTS o 22 LTS
- **Angular CLI**: 21.x
- **SQL Server**: 2022 (imagen `mcr.microsoft.com/mssql/server:2022-latest`)
- **EF Core**: 9.0.0
- **Angular Material**: alineado a Angular 21

## Plataforma de desarrollo

- macOS con Apple Silicon (M3).
- IDE primario: **Visual Studio Code** con C# Dev Kit y extensiones Angular.
- **No usar Visual Studio for Mac** (descontinuado).
- **SQL Server corre en Docker** con `platform: linux/amd64` (emulación Rosetta).

## Estructura de carpetas raíz del repositorio

```
cliente-orders-app/
├── docs/                    ← Esta documentación
├── backend/                 ← Solución .NET
│   ├── ClienteOrders.sln
│   ├── src/
│   │   ├── ClienteOrders.Domain/
│   │   ├── ClienteOrders.Application/
│   │   ├── ClienteOrders.Infrastructure/
│   │   └── ClienteOrders.API/
│   └── tests/
│       ├── ClienteOrders.UnitTests/
│       └── ClienteOrders.IntegrationTests/
├── frontend/                ← Proyecto Angular
│   └── clienteorders-web/
├── docker/                  ← Dockerfiles y compose
│   ├── docker-compose.yml
│   └── docker-compose.dev.yml
├── .gitignore
└── README.md
```

## Cómo trabajar con Claude Code en este proyecto

- Cuando te pida implementar algo, primero lee el `.md` específico de esa tarea.
- Si el `.md` no existe (está marcado como "pendiente"), avísame antes de improvisar.
- Si encuentras una contradicción entre dos `.md`, detente y avísame.
- Si necesitas tomar una decisión no documentada, primero pregunta o documenta el supuesto en el código con un comentario `// SUPUESTO:`.
