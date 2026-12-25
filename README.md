# DeLaSur

Sistema de gestión de operaciones para joyería: compras, recepción de mercancía, materias primas (gemas y metales), inventario en bóvedas y usuarios.

## Estructura del repositorio

```
DeLaSur10/
├── de-la-sur-backend/      # API REST (.NET 10, Clean Architecture)
├── de-la-sur-backoffice/   # Panel administrativo (React 19 + Vite)
├── de-la-sur-store/        # Tienda pública (React + Vite)
├── docker-compose.yml      # SQL Server 2022 para desarrollo local
├── package.json            # Script para levantar backend y frontend juntos
└── docs/
    └── ESTADO-ACTUAL.md    # Inventario detallado de lo implementado y pendiente
```

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (para el backoffice)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (SQL Server local) o una instancia de SQL Server

## Inicio rápido

### 1. Base de datos

Crear un archivo `.env` en la raíz del proyecto con la contraseña de SA:

```env
SA_PASSWORD=TuContraseñaSegura123!
```

Levantar SQL Server:

```powershell
docker compose up -d
```

Aplicar migraciones:

```powershell
cd de-la-sur-backend\src\DeLaSur.Api
dotnet ef database update --project ..\DeLaSur.Infrastructure\DeLaSur.Infrastructure.csproj
```

La cadena de conexión de desarrollo está en `de-la-sur-backend/src/DeLaSur.Api/appsettings.Development.json`. Debe coincidir con el usuario y contraseña configurados en Docker.

### 2. Backend (API)

```powershell
cd de-la-sur-backend\src\DeLaSur.Api
dotnet run
```

- URL: `http://localhost:5000`
- Swagger (solo en Development): `http://localhost:5000/swagger`
- Health check: `http://localhost:5000/health`

### 3. Backoffice (frontend)

```powershell
cd de-la-sur-backoffice
npm install
npm run dev
```

- URL: `http://localhost:5173`
- Variable de entorno: `VITE_API_URL=http://localhost:5000` (archivo `.env`)

### 4. Levantar ambos a la vez

Desde la raíz del proyecto:

```powershell
npm run dev
```

Abre dos terminales: una con la API y otra con Vite.

## Arquitectura general

```mermaid
flowchart LR
    subgraph frontend [Backoffice]
        React[React 19 + Vite]
    end

    subgraph backend [Backend]
        API[DeLaSur.Api]
        App[DeLaSur.Application]
        Domain[DeLaSur.Domain]
        Infra[DeLaSur.Infrastructure]
    end

    DB[(SQL Server)]

    React -->|REST /api| API
    API --> App
    App --> Domain
    API --> Infra
    Infra --> App
    Infra --> DB
```

| Componente | Tecnologías |
|------------|-------------|
| **Backend** | .NET 10, Minimal APIs, EF Core 10, JWT, FluentValidation, Serilog, CQRS |
| **Backoffice** | React 19, TypeScript, Vite 7, React Router 7, Bootstrap 5, TanStack Table, Axios |
| **Base de datos** | SQL Server 2022 |

## Módulos del dominio

| Módulo | Backend | Backoffice |
|--------|---------|------------|
| Usuarios y autenticación | Sesiones y gestión de usuarios/roles | Login y administración de usuarios |
| Compras | Registro, edición, confirmación y cancelación | Listado y editor |
| Recepción de mercancía | Registro con actualización de inventario | Recepción de compras pendientes |
| Materias primas | Catálogos, gemas y metales | Gestión de materias primas |
| Productos | Productos, recetas e imágenes | Gestión de productos |
| Inventario / bóvedas | Gestión de bóvedas y existencias | Gestión de bóvedas |
| Dashboard | Consultas de resumen | Panel de indicadores |
| Fabricación | Órdenes y consumo de materiales | Gestión de fabricación |
| Comercial | Ventas, precios y facturación electrónica | Ventas, precios y comprobantes |
| Tienda | Catálogo público, cuentas y checkout Izipay | Frontend separado en `de-la-sur-store` |

La tienda se ejecuta en el puerto 5174. Los pagos y correos requieren configuración de sus proveedores.

## Documentación adicional

- [Arquitectura y mantenimiento](docs/ARQUITECTURA.md) — responsabilidades, consistencia de imágenes y verificaciones

- [Estado actual del proyecto](docs/ESTADO-ACTUAL.md) — detalle de endpoints, entidades, pantallas, gaps y pendientes
- [Flujos completos de la aplicación](docs/FLUJOS-DE-LA-APLICACION.md) — actores, seguridad, backoffice, tienda, pagos, inventario e integraciones
- [Backend](de-la-sur-backend/README.md) — capas, API y configuración
- [Backoffice](de-la-sur-backoffice/README.md) — rutas, componentes e integración con la API
