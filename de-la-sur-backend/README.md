# DeLaSur — Backend

API REST para el sistema DeLaSur. Construida con .NET 10 y Clean Architecture.

## Estructura de la solución

```
de-la-sur-backend/
├── DeLaSur.slnx
├── Directory.Build.props      # Target net10.0, analizadores
├── Directory.Packages.props   # Versiones centralizadas de NuGet
└── src/
    ├── DeLaSur.Api/           # Capa de presentación (endpoints)
    ├── DeLaSur.Application/   # Casos de uso (CQRS)
    ├── DeLaSur.Domain/        # Entidades y reglas de dominio
    ├── DeLaSur.Infrastructure/# EF Core, auth, servicios externos
    └── DeLaSur.SharedKernel/  # Abstracciones compartidas
```

## Dependencias entre capas

```
Api → Infrastructure → Application → Domain → SharedKernel
```

## Ejecutar en desarrollo

```powershell
cd src\DeLaSur.Api
dotnet run
```

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger` (solo en Development)

## Base de datos

### Prerrequisitos

SQL Server accesible en `localhost:1433`. Desde la raíz del monorepo:

```powershell
docker compose up -d
```

### Migraciones

```powershell
cd src\DeLaSur.Api
dotnet ef database update --project ..\DeLaSur.Infrastructure\DeLaSur.Infrastructure.csproj
```

Para crear una nueva migración:

```powershell
dotnet ef migrations add NombreMigracion --project ..\DeLaSur.Infrastructure\DeLaSur.Infrastructure.csproj --startup-project .
```

### Configuración

Editar `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "Database": "Server=localhost,1433;Database=DeLaSur;User Id=sa;Password=...;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Secret": "...",
    "Issuer": "clean-architecture",
    "Audience": "developers",
    "ExpirationInMinutes": 60
  }
}
```

## API — Endpoints

Todos bajo el prefijo `/api`.

Los endpoints se agrupan por feature en `src/DeLaSur.Api/Endpoints`. Swagger en Development
es la referencia del contrato HTTP y sus requisitos de autorización.

- Backoffice: usuarios, compras, recepción, materias primas, productos, bóvedas, fabricación,
  precios, ventas, facturación, datos maestros y reclamaciones.
- Tienda: catálogo público, `/store/auth/*`, `/store/checkout`,
  `/store/checkout/{transactionId}` y `/store/payments/izipay/notification`.
- Los endpoints delegan los casos de uso de tienda y productos a handlers de Application.
  Izipay y el correo de cuentas se implementan en Infrastructure mediante interfaces de Application.

### Salud

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/health` | Health check (incluye SQL Server) |

Consulta [Arquitectura y mantenimiento](../docs/ARQUITECTURA.md) para los límites entre capas
y la política de consistencia de imágenes.

## Patrones de la capa Application

Cada feature sigue la estructura vertical:

```
Application/
└── Purchasing/
    ├── Get/
    │   ├── GetPurchaseQuery.cs
    │   ├── GetPurchaseQueryHandler.cs
    │   └── GetPurchaseResponse.cs
    ├── Register/
    └── Update/
```

Los handlers se registran automáticamente con Scrutor al escanear el ensamblado.

## CORS

Permite peticiones desde `http://localhost:5173` (Vite dev server del backoffice).

## Build

```powershell
dotnet build DeLaSur.slnx
```

## Pagos con Izipay

Configura estos valores mediante secretos o variables de entorno; no almacenes llaves reales en `appsettings.json`:

```text
Izipay__UseSandbox=true
Izipay__MerchantCode=...
Izipay__ApiKey=...
Izipay__HashKey=...
Izipay__PublicKey=...
Izipay__NotificationUrl=https://api.tudominio.com/api/store/payments/izipay/notification
```

Obtén estas credenciales en el panel de comercio de Izipay, sección Desarrolladores/Claves. La URL de
notificación debe ser pública y HTTPS. Antes de iniciar la API aplica la migración pendiente con
`dotnet ef database update --project src/DeLaSur.Infrastructure --startup-project src/DeLaSur.Api`.

## Documentación del estado del proyecto

Ver [docs/ESTADO-ACTUAL.md](../docs/ESTADO-ACTUAL.md) en la raíz del repositorio.
