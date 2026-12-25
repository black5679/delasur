# Estado actual del proyecto DeLaSur

Documento de referencia sobre lo que está implementado, lo que está parcialmente hecho y lo que falta. Última revisión: julio 2026.

---

## Propósito del sistema

DeLaSur es una plataforma interna para operaciones de joyería. Cubre el ciclo:

1. **Compras** — registrar órdenes de compra con ítems (gemas, metales, etc.)
2. **Recepción** — registrar la llegada de mercancía y actualizar inventario
3. **Materias primas** — catálogo de gemas y metales con atributos (corte, color, claridad, pureza)
4. **Inventario** — stock por bóveda (`Vault`, `ItemStock`)
5. **Usuarios** — autenticación JWT y gestión básica

---

## Backend (`de-la-sur-backend`)

### Arquitectura

Clean Architecture con cinco proyectos:

| Proyecto | Responsabilidad |
|----------|-----------------|
| `DeLaSur.Api` | Endpoints Minimal API, Swagger, CORS, middleware |
| `DeLaSur.Application` | CQRS (commands/queries), validadores, handlers |
| `DeLaSur.Domain` | Entidades, eventos de dominio, errores de negocio |
| `DeLaSur.Infrastructure` | EF Core, JWT, hashing de contraseñas, permisos |
| `DeLaSur.SharedKernel` | `Result`, `Entity`, `AuditableEntity`, abstracciones comunes |

**Patrones:** CQRS, Result pattern, domain events (post-`SaveChanges`), FluentValidation con pipeline decorador, Serilog.

### Endpoints expuestos

Prefijo base: `/api`

| Método | Ruta | Auth | Estado |
|--------|------|------|--------|
| `POST` | `/api/users/login` | No | Implementado |
| `POST` | `/api/Users/register` | No | Implementado |
| `GET` | `/api/Users` | Sí | Implementado — devuelve `name` y `email` |
| `GET` | `/api/Users/{userId}` | Sí (`users:access`) | Implementado — permisos aún vacíos |
| `GET` | `/api/Catalog` | No | Implementado — respuesta mínima (`id`) |
| `GET` | `/api/Purchasing` | Sí | Implementado |
| `GET` | `/api/Purchasing/{purchaseId}` | JWT | Implementado |
| `POST` | `/api/Purchasing` | JWT | Implementado |
| `PUT` | `/api/Purchasing/{purchaseId}` | JWT | Implementado |
| `DELETE` | `/api/Purchasing/{purchaseId}` | JWT | Implementado |
| `POST` | `/api/Receiving` | Sí | Implementado — actualiza inventario |
| `GET` | `/api/RawMaterials/gems` | Sí | Implementado — listado para el backoffice |
| `POST` | `/api/RawMaterials/register-gem` | Sí | Implementado |
| `POST` | `/api/Billing/invoices` | Sí (`Admin`) | Sandbox Nubefact con datos de ejemplo |
| `GET` | `/health` | No | Health check SQL Server |

### Handlers sin endpoint HTTP

| Handler | Descripción |
|---------|-------------|
| `RegisterMetalCommandHandler` | Registro de metales — lógica lista, sin ruta API |
| `RegisterOrUpdateInventoryCommandHandler` | Usado internamente desde recepción |

### Entidades de dominio

**Usuarios:** `User`

**Catálogo:** `Item`

**Productos:** `Product` (vinculado a `Item`)

**Compras:** `Purchase`, `PurchaseItem`

**Recepción:** `GoodsReceipt`, `GoodsReceiptItem`

**Inventario:** `Vault`, `VaultType`, `ItemStock`

**Materias primas:**
- `Gem`, `Metal`
- Lookups: `GemCategory`, `GemSubcategory`, `MetalCategory`, `MetalSubcategory`, `Clarity`, `Color`, `Cut`, `Purity`

### Base de datos

- **Motor:** SQL Server
- **Migraciones:** creación inicial, índice único de `ItemStock`, corrección de relaciones de recepción, control de concurrencia de inventario y roles de usuario.
- **Esquema:** `dbo`

**Tablas creadas:** `User`, `Item`, `Gem`, `Metal`, `Product`, `Purchase`, `PurchaseItem`, `GoodsReceipt`, `GoodsReceiptItem`, `Vault`, `VaultType`, `ItemStock`, `Clarity`, `Color`, `Cut`, `GemSubcategory`, `MetalSubcategory`, `Purity`

**DbSets activos en el contexto:** `Users`, `Items`, `ItemStocks`, `Gems`, `Metals`, `Purchases`, `GoodsReceipts`

**Notas:**
- `GemCategory` y `MetalCategory` existen como clases de dominio pero no tienen tabla propia; solo FK en subcategorías.
- Las migraciones automáticas están **desactivadas** en `Program.cs` (`ApplyMigrations()` comentado).

### Configuración relevante

| Archivo | Contenido |
|---------|-----------|
| `appsettings.Development.json` | Connection string, JWT, Serilog (Console + Seq) |
| CORS | Origen permitido: `http://localhost:5173` |
| Puerto API | `http://localhost:5000` |

### Pendientes explícitos en código

- `UserRegisteredDomainEventHandler` — verificación por email sin implementar.
- Swagger con autenticación JWT — comentado en extensiones de servicios.

---

## Backoffice (`de-la-sur-backoffice`)

### Stack

React 19, TypeScript 5.9, Vite 7, React Router 7, Bootstrap 5, TanStack React Table 8, Axios, React Hook Form + Yup, React Cookie.

Alias de rutas: `@/` → `src/`

### Rutas y pantallas

| Ruta | Pantalla | Estado |
|------|----------|--------|
| `/sign-in` | Login | Funcional |
| `/dashboard` | Dashboard | Stub vacío |
| `/users` | Listado de usuarios | Parcial — solo lectura |
| `/purchasing` | Compras (CRUD) | **Módulo más completo** |
| `/vaults` | Bóvedas | Stub vacío |
| `/not-found`, `/internal-server-error` | Errores | Plantilla |
| `/auth/sign-up`, `/auth/reset-password` | Enlaces en login | Sin ruta definida |

**Vistas existentes pero no enrutadas:**
- `src/views/raw-materials/gems/` — mantenimiento de gemas (componente incompleto)

### Menú lateral (Operaciones / Gestión)

- Dashboard 1 → `/dashboard`
- Usuarios → `/users`
- Compras → `/purchasing`
- Bóvedas → `/vaults`

### Autenticación

- Login contra `POST /api/users/login`
- JWT guardado en cookie `_DELASUR_AUTH_KEY_`
- `ProtectedRoute` redirige a `/sign-in` si no hay token
- Cliente HTTP adjunta `Authorization: Bearer` y redirige en 401

### Integración con la API

| Módulo frontend | Ruta que usa | Ruta backend | ¿Coincide? |
|-----------------|--------------|--------------|------------|
| `users.api.ts` | `POST /users/login`, `GET /users` | `POST /users/login`, `GET /Users` | Parcial — listado sin `id` |
| `purchasing.api.ts` | CRUD `/purchasing` | CRUD `/Purchasing` | Sí (case-insensitive en Windows) |
| `products.api.ts` | `GET /catalog` | `GET /Catalog` | Sí |
| `raw-materials.api.ts` | `GET /rawMaterials/gems` | Solo `POST /RawMaterials/register-gem` | **No coincide** |

### Componentes principales

- **Layout:** `MainLayout`, sidenav, topbar, footer
- **Tablas:** `DataTable`, `TablePagination`, `DeleteConfirmationModal`
- **Compras:** `PurchasesCard` con selector de gemas en líneas de ítem
- **Usuarios:** `CustomersCard` — botones de editar/eliminar/registrar son solo UI

---

## Matriz de madurez por funcionalidad

| Funcionalidad | Backend | Frontend | Integración |
|---------------|---------|----------|-------------|
| Login / JWT | Completo | Completo | OK |
| Registro de usuarios | Completo | Sin UI | — |
| Listado usuarios | Parcial (sin `id`) | Solo lectura | Parcial |
| Compras CRUD | Completo | Completo | OK |
| Recepción mercancía | Completo | Sin UI | — |
| Registro gemas | Completo | Vista sin ruta | Parcial |
| Registro metales | Handler sin API | Sin UI | — |
| Catálogo / productos | Listado mínimo | Ruta incorrecta | Roto |
| Bóvedas / inventario | Esquema BD | Stub | — |
| Dashboard | — | Stub | — |
| Permisos | Roles `Admin` y `Operator` | — | Aplicados a usuarios, compras, recepción y materias primas |

---

## Infraestructura y calidad

| Aspecto | Estado |
|---------|--------|
| Tests automatizados | Pruebas de dominio y de Application con SQLite en memoria para roles, stock y recepción |
| Dockerfile | Referenciado en comentarios, no presente |
| Seq (logging) | Configurado en appsettings, no en docker-compose |
| Auto-migraciones | Desactivadas |
| Secretos | JWT y contraseña BD en `appsettings.Development.json` (mover a User Secrets en producción) |

---

## Próximos pasos sugeridos

1. **Alinear rutas frontend ↔ backend** — materias primas y respuesta de usuarios con `id`.
2. **Exponer endpoints faltantes** — listar gemas/metales, registrar metal, CRUD de bóvedas.
3. **Completar permisos** — implementar `PermissionProvider` y aplicar permisos específicos por operación.
4. **Enrutar y terminar vista de gemas** — conectar con API de listado/registro.
5. **UI de recepción** — consumir `POST /api/Receiving`.
6. **Activar migraciones en dev** o documentar flujo EF CLI en CI.
7. **Agregar tests** — al menos integración en compras y recepción.
