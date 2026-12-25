# Guía de idioma del backoffice

Esta guía define el idioma que debe utilizarse en el código y en la interfaz de `de-la-sur-backoffice`.

## Regla general

- El código y los conceptos técnicos se escriben en **inglés**.
- Todo texto visible para el usuario se escribe en **español**.

## Código: inglés

Deben escribirse en inglés:

- Nombres de archivos, carpetas, componentes, hooks y helpers.
- Variables, constantes, funciones, parámetros, propiedades y tipos.
- Interfaces, enums y valores internos de estados.
- Rutas técnicas, nombres de endpoints y claves de configuración.
- Clases CSS/SCSS y nombres de variables SCSS.
- Mensajes de commits y nombres de ramas, cuando corresponda.

Ejemplo:

```tsx
const activeUsers = users.filter((user) => user.isActive);

const openUserEditor = () => {
  setEditorVisible(true);
};
```

No se deben mezclar idiomas en un mismo identificador. Por ejemplo, evitar nombres como `usuariosActivos`, `getProveedores` o `openFormulario`.

## Comentarios y documentación: español

Los comentarios técnicos, `TODO`, `FIXME`, documentación interna y archivos Markdown del proyecto deben escribirse en español.

Los comentarios deben explicar el motivo de una decisión o una restricción; no deben repetir literalmente lo que hace el código.

```ts
// Mantiene la selección original al actualizar los datos del catálogo.
const selectedProductId = form.productId;
```

## Interfaz: español

Deben escribirse en español:

- Títulos, etiquetas y placeholders.
- Botones, menús y breadcrumbs.
- Mensajes de confirmación, éxito, advertencia y error.
- Estados presentados al usuario.
- Textos de ayuda, estados vacíos y validaciones del formulario.
- Atributos accesibles como `aria-label`, `title` y texto alternativo.

Ejemplo:

```tsx
<Form.Label>Correo electrónico</Form.Label>
<Form.Control placeholder="Buscar usuario" />
<Button>Guardar usuario</Button>
```

El español debe usar correctamente tildes, signos de apertura y la codificación UTF-8: `Bóvedas`, `Contraseña`, `¿Continuar?`.

## Valores internos y presentación

Los valores usados por la API permanecen en inglés y se traducen únicamente al mostrarlos.

```ts
const statusLabels = {
  Pending: "Pendiente",
  Confirmed: "Confirmada",
} as const;
```

No se deben enviar traducciones a la API si el contrato espera valores internos en inglés.

## Errores

- Los errores técnicos registrados para diagnóstico pueden estar en inglés.
- Los mensajes mostrados al usuario deben estar en español, ser claros y evitar detalles internos.
- No se debe mostrar directamente un error técnico de la API sin una adaptación para la interfaz.

## Datos del negocio

Los nombres propios, códigos, SKU y valores ingresados por el usuario se conservan tal como fueron registrados. Los códigos técnicos establecidos, como `RAW` o `FINISHED`, no se traducen en los contratos; su descripción visible sí debe mostrarse en español.

## Excepciones

Se permite conservar términos estándar sin una traducción clara cuando forman parte de una tecnología o contrato externo, por ejemplo: `API`, `SKU`, `URL`, `login` o nombres oficiales de librerías.

Ante una duda, aplicar esta prioridad:

1. Compatibilidad con contratos existentes.
2. Inglés para implementación técnica.
3. Español para experiencia de usuario.