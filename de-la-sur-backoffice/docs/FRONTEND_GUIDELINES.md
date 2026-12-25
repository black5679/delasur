# Guía de desarrollo frontend

Este documento define las convenciones para desarrollar y mantener `de-la-sur-backoffice`.

## Tecnologías

- React con TypeScript.
- Vite para desarrollo y compilación.
- React Bootstrap para componentes base.
- React Select mediante el wrapper compartido del proyecto.
- SCSS para estilos.
- Axios mediante los helpers de API existentes.

## Idioma

Las reglas completas están en [LANGUAGE_GUIDELINES.md](./LANGUAGE_GUIDELINES.md).

- Código, identificadores, tipos y nombres de archivos: inglés.
- Comentarios y documentación: español.
- Labels, mensajes, botones y demás contenido visible: español.
- Valores internos de contratos y estados: inglés, con traducción al mostrarlos.

## Estructura

```text
src/
├── assets/scss/          # Todos los estilos SCSS
│   ├── components/       # Estilos de componentes compartidos
│   ├── config/           # Configuración visual y variables raíz
│   ├── pages/            # Estilos de páginas generales
│   ├── structure/        # Layout, topbar, menú y footer
│   └── views/            # Estilos específicos de módulos
├── components/           # Componentes reutilizables
│   └── wrappers/         # Adaptadores de librerías externas
├── helpers/api/          # Clientes y funciones de acceso a la API
├── hooks/                # Estado y lógica reutilizable
├── routes/               # Definición de rutas
├── types/                # Contratos TypeScript
└── views/                # Páginas y módulos funcionales
```

Cada módulo debe reutilizar la estructura existente antes de crear carpetas o abstracciones nuevas.

## SCSS

Todos los archivos `.scss` deben estar dentro de `src/assets/scss`.

- No importar archivos SCSS directamente desde componentes `.tsx` o archivos `.ts`.
- Registrar los parciales y estilos de vistas desde `src/assets/scss/app.scss`.
- Los estilos específicos de una vista deben ubicarse en `assets/scss/views`.
- Los estilos reutilizables deben ubicarse en `assets/scss/components`.
- Usar nombres de clases en inglés y con un prefijo que identifique el módulo.
- Evitar estilos inline, salvo valores realmente dinámicos que no puedan expresarse con clases.
- Reutilizar variables y tokens del tema antes de introducir colores o medidas nuevas.
- Incluir comportamiento responsivo cuando una barra de acciones o tabla pueda desbordarse.

Ejemplo:

```scss
.users-toolbar {
  display: flex;
  align-items: center;
  gap: .75rem;
}
```

## Componentes compartidos

Antes de crear un componente nuevo, revisar `src/components` y `src/components/wrappers`.

### Select

Los selects de formularios y filtros deben usar:

```tsx
import Select from "@/components/wrappers/Select";
```

No usar `<select>` nativo ni `Form.Select` cuando el wrapper pueda cubrir el caso.

Las opciones deben ser tipadas y separar el valor interno de la etiqueta visible:

```tsx
type StatusOption = { value: string; label: string };

const statusOptions: StatusOption[] = [
  { value: "Pending", label: "Pendiente" },
  { value: "Confirmed", label: "Confirmada" },
];
```

### Botones de icono

Usar la clase global `btn-icon` para botones que solo contienen un icono. Siempre deben incluir `title` o `aria-label` en español.

```tsx
<Button className="btn-icon" title="Actualizar">
  <LuRefreshCw />
</Button>
```

## Vistas y módulos

Una vista debe encargarse principalmente de composición y presentación.

- Extraer lógica reutilizable a hooks.
- Extraer acceso HTTP a `helpers/api`.
- Mantener contratos en `types`.
- Evitar componentes excesivamente grandes; dividirlos cuando tengan responsabilidades independientes.
- Mantener estados de carga, error y lista vacía.
- Mostrar confirmación antes de acciones destructivas.
- Deshabilitar acciones mientras una operación esté en curso.

## Formularios y validaciones

- Validar en frontend para ofrecer respuesta inmediata al usuario.
- La API debe repetir las validaciones críticas; el frontend no sustituye la validación del backend.
- Mostrar mensajes específicos y accionables en español.
- Marcar visualmente campos inválidos mediante las propiedades de los componentes compartidos.
- No enviar identificadores `0`, valores vacíos inválidos ni datos inconsistentes.
- Mantener opcionales los campos que el negocio define como opcionales.
- Evitar perder datos ingresados cuando falle una solicitud.

## Acceso a la API

- No realizar solicitudes HTTP directamente desde la vista.
- Crear o reutilizar funciones en `src/helpers/api`.
- Mantener los endpoints y valores de contrato en inglés.
- Tipar solicitudes y respuestas.
- No mostrar directamente detalles técnicos devueltos por el servidor.
- Recargar únicamente la información afectada después de una mutación.

## Estado y efectos

- Mantener dependencias correctas en `useEffect`, `useMemo` y `useCallback`.
- Evitar efectos que dupliquen mutaciones o solicitudes no idempotentes.
- Asumir que React Strict Mode puede ejecutar efectos más de una vez durante desarrollo.
- Limpiar suscripciones, temporizadores y solicitudes cancelables cuando corresponda.

## Accesibilidad

- Todos los controles deben tener label, `aria-label` o texto accesible.
- No eliminar indicadores de foco sin proporcionar una alternativa visible.
- Las acciones no deben depender únicamente del color.
- Los elementos interactivos deben ser utilizables con teclado.
- Los modales deben conservar títulos claros y un orden de foco razonable.

## Diseño responsivo

- Las barras de herramientas deben mantenerse compactas en escritorio y apilarse en pantallas pequeñas.
- Evitar anchos flexibles sin límite en filtros y selects.
- Usar tablas responsivas cuando el contenido tenga varias columnas.
- Los botones principales pueden ocupar el ancho completo en móvil cuando sea necesario.

## Verificación

Después de modificar el frontend se debe ejecutar:

```bash
npm run build
```

Antes de finalizar un cambio, verificar:

1. Que TypeScript compile sin errores.
2. Que no existan imports SCSS desde archivos TypeScript.
3. Que todos los SCSS estén dentro de `src/assets/scss`.
4. Que los textos visibles estén en español y correctamente acentuados.
5. Que los filtros, formularios y estados vacíos funcionen.
6. Que la vista sea utilizable en escritorio y móvil.
7. Que no se hayan duplicado componentes o estilos existentes.