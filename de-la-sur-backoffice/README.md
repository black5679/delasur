# DeLaSur — Backoffice

Panel administrativo web para operaciones internas de DeLaSur.

## Stack

| Tecnología | Versión | Uso |
|------------|---------|-----|
| React | 19 | UI |
| TypeScript | 5.9 | Tipado |
| Vite | 7 | Bundler y dev server |
| React Router | 7 | Enrutamiento |
| Bootstrap + React Bootstrap | 5 | Estilos y componentes |
| TanStack React Table | 8 | Tablas de datos |
| Axios | — | Cliente HTTP |
| React Hook Form + Yup | — | Formularios (login) |
| React Cookie | — | Almacenamiento del JWT |

## Ejecutar en desarrollo

```powershell
npm install
npm run dev
```

- URL: `http://localhost:5173`
- Requiere la API en ejecución (`http://localhost:5000`)

### Variables de entorno

Archivo `.env`:

```env
VITE_API_URL=http://localhost:5000
```

## Scripts

| Comando | Descripción |
|---------|-------------|
| `npm run dev` | Servidor de desarrollo con HMR |
| `npm run build` | Compilación de producción (`dist/`) |
| `npm run preview` | Vista previa del build |
| `npm run lint` | ESLint |

## Estructura del código

```
src/
├── assets/scss/          # Estilos globales
├── components/           # Componentes reutilizables (tablas, modales, etc.)
├── context/              # Auth context
├── helpers/
│   ├── api/              # Clientes por módulo (users, purchasing, ...)
│   └── httpClient.ts     # Axios con JWT y manejo de 401
├── hooks/                # useLogin, usePurchasing, useUser, ...
├── layouts/              # MainLayout, sidenav, topbar
├── routes/               # Definición de rutas y ProtectedRoute
├── types/                # Tipos TypeScript
└── views/                # Páginas por módulo
    ├── dashboard/
    ├── purchasing/       # Módulo más completo
    ├── users/
    ├── inventory/vaults/
    ├── raw-materials/gems/  # Existe pero no enrutada
    └── sign-in/
```

## Rutas

| Ruta | Pantalla | Estado |
|------|----------|--------|
| `/sign-in` | Login | Funcional |
| `/dashboard` | Dashboard | Stub |
| `/users` | Usuarios | Solo lectura |
| `/purchasing` | Compras | CRUD completo |
| `/vaults/vaults` | Bóvedas | Stub (menú apunta a `/vaults`) |

Las rutas protegidas requieren JWT válido en cookie `_DELASUR_AUTH_KEY_`.

## Integración con la API

El cliente HTTP (`helpers/httpClient.ts`):

1. Prefija todas las peticiones con `/api`
2. Adjunta `Authorization: Bearer {token}` desde la cookie
3. Redirige a `/sign-in` en respuestas 401

### Módulos API

| Archivo | Endpoints consumidos |
|---------|---------------------|
| `users.api.ts` | Login, listado de usuarios |
| `purchasing.api.ts` | CRUD de compras |
| `products.api.ts` | Catálogo (ruta pendiente de alinear con backend) |
| `raw-materials.api.ts` | Gemas (ruta pendiente de alinear con backend) |

## Menú de navegación

Definido en `src/layouts/components/data.ts`:

- **Dashboards** → Dashboard 1
- **Operaciones / Gestión**
  - Usuarios
  - Compras
  - Bóvedas

## Alias de importación

```typescript
import Component from '@/components/Component'
```

Configurado en `vite.config.ts` y `tsconfig`.

## Documentación del estado del proyecto

Ver [docs/ESTADO-ACTUAL.md](../docs/ESTADO-ACTUAL.md) en la raíz del repositorio.
