# Flujos de la aplicación De La Sur

Última revisión: 6 de septiembre de 2026.

Este documento describe los flujos funcionales implementados en De La Sur. La fuente de verdad es el código actual de la API, el backoffice y la tienda; no representa funcionalidades futuras.

## 1. Visión general

La solución tiene tres aplicaciones y servicios externos:

```mermaid
flowchart LR
    BO[Backoffice React :5173] -->|REST + JWT| API[API .NET :5000]
    Store[Tienda React :5174] -->|REST + JWT de cliente| API
    API --> DB[(SQL Server)]
    API --> S3[S3 / MinIO]
    API --> IZI[Izipay]
    API --> NUBE[Nubefact]
    API --> MAIL[Resend]
```

- **Backoffice:** administración y operación interna.
- **Tienda:** catálogo público, cuenta de cliente, carrito, pago y Libro de Reclamaciones.
- **API:** Minimal APIs, CQRS, validación, autorización, transacciones y persistencia con EF Core.
- **SQL Server:** datos transaccionales, catálogos, usuarios, inventario y auditoría.
- **S3/MinIO:** archivos de imágenes de productos; la base de datos conserva sus metadatos y claves.
- **Izipay:** autorización de pagos de la tienda.
- **Nubefact:** emisión electrónica posterior al registro de una venta.
- **Resend:** correos de cuenta y notificaciones.

## 2. Actores y seguridad

### 2.1 Actores

| Actor | Canal | Responsabilidad |
|---|---|---|
| Administrador | Backoffice | Configuración, usuarios, maestros y módulos operativos autorizados. |
| Operador | Backoffice | Operación diaria según los permisos de sus roles. |
| Cliente | Tienda | Cuenta, carrito, checkout y consulta de su compra. |
| Consumidor | Tienda pública | Registro y seguimiento de reclamos, sin iniciar sesión. |
| Procesador interno | Backend | Emisión secuencial de comprobantes electrónicos pendientes. |
| Izipay | Webhook/IPN | Confirma el resultado real del pago. |

### 2.2 Autorización del backoffice

El JWT identifica al usuario. Los roles se convierten en permisos y cada endpoint sensible exige su política correspondiente.

| Permiso | Módulo |
|---|---|
| `users:manage` | Usuarios |
| `purchasing:manage` | Compras |
| `receiving:register` | Entrada de mercadería |
| `raw-materials:read` / `raw-materials:manage` | Materias primas |
| `sales:manage` | Ventas |
| `billing:issue` | Facturación electrónica |
| `pricing:manage` | Precios |
| `suppliers:manage` | Proveedores |
| `vaults:manage` | Bóvedas |
| `products:manage` | Productos y tipos de espacio |
| `manufacturing:manage` | Fabricación |
| `master-data:manage` | Datos maestros |
| `complaints:manage` | Gestión de reclamos |

El menú oculta opciones sin autorización y las rutas administrativas vuelven a validar el acceso. La API es siempre la última barrera de seguridad.

## 3. Autenticación del backoffice

### 3.1 Inicio de sesión

1. El usuario abre `/sign-in` e ingresa correo, contraseña y la opción **Recordar sesión**.
2. El frontend llama a `POST /api/users/login`.
3. La API valida que el usuario exista, esté activo y que la contraseña coincida.
4. La API devuelve un access token JWT y escribe el refresh token en una cookie `HttpOnly`, `Secure` y `SameSite=Strict`.
5. El frontend guarda el access token en una cookie y consulta `GET /api/users/me` para cargar nombre, roles y permisos.
6. El usuario regresa a la ruta solicitada o al resumen.

Si **Recordar sesión** está marcado, las cookies persisten siete días. Si está desmarcado, son cookies de sesión y el navegador las elimina al cerrarse.

### 3.2 Renovación del token

1. El cliente adjunta el access token como `Authorization: Bearer`.
2. Si una solicitud protegida responde `401`, el interceptor realiza una sola llamada compartida a `POST /api/users/refresh`.
3. La API valida el refresh token almacenado mediante su hash y fecha de expiración.
4. El refresh token se rota y se genera un access token nuevo.
5. Las solicitudes concurrentes esperan la misma renovación; después se reintenta la solicitud original.
6. La persistencia elegida en **Recordar sesión** se conserva durante la rotación.

Si el refresh token es inválido o expiró, se eliminan las cookies y se redirige a `/sign-in`.

### 3.3 Cierre de sesión

1. El usuario selecciona cerrar sesión.
2. El frontend llama a `POST /api/users/logout`.
3. La API revoca el refresh token en la base de datos y elimina sus cookies.
4. El frontend borra el access token, los datos del usuario y la preferencia de persistencia.

## 4. Inicio o dashboard

1. Al entrar a `/dashboard`, el backoffice llama únicamente a `GET /api/Dashboard`.
2. El endpoint agrega los indicadores necesarios sin descargar las bandejas completas.
3. La pantalla presenta el resumen operativo y accesos a los módulos permitidos.

El dashboard no debe calcular indicadores llamando a ventas, compras u otras listas completas.

## 5. Usuarios

1. Un administrador abre `/users`.
2. Consulta los usuarios, roles y permisos disponibles.
3. Puede crear o actualizar un usuario y asignarle roles.
4. El correo debe ser único.
5. Una baja es lógica: el registro permanece y cambia `IsActive`.
6. No se permite desactivar al usuario actual ni al último administrador activo.

El alta pública inicial del backoffice existe para inicializar el sistema; después, la administración requiere permisos.

## 6. Datos maestros

La ruta `/master-data` y `/api/ReferenceData/manage/{catalog}` requieren `master-data:manage`.

1. La pantalla selecciona un catálogo compatible.
2. `GET` obtiene sus registros activos e inactivos para mantenimiento.
3. `POST` crea un código, nombre y orden de presentación.
4. `PUT` actualiza el registro o cambia su vigencia.
5. Los registros referenciados no se eliminan físicamente.

Entre los datos maestros están estados de compra, fabricación y facturación electrónica, monedas, tipos documentarios, condiciones de pago, unidades, categorías y subtipos. Los tipos legales de reclamo y de bien permanecen como valores fijos del dominio.

`GET /api/ReferenceData` devuelve el conjunto compacto necesario para poblar formularios; no es el endpoint de mantenimiento.

## 7. Proveedores

1. `/suppliers` lista y filtra proveedores.
2. El operador registra razón social o nombre, documento y datos de contacto.
3. Tipo y número de documento no pueden duplicarse.
4. Los proveedores activos aparecen en nuevas compras.
5. `DELETE /api/Suppliers/{id}` mantiene compatibilidad HTTP, pero ejecuta una desactivación lógica.
6. Las consultas operativas excluyen registros inactivos salvo cuando se necesita mostrar un histórico o editar una relación existente.

## 8. Compras

### 8.1 Registro y edición

1. Desde `/purchasing/new`, el usuario selecciona un proveedor activo.
2. Completa comprobante, moneda, condición de pago, fechas, descuentos, impuestos, otros costos y observaciones.
3. Agrega una o más materias primas con unidad, dimensiones, quilataje, cantidad y precio.
4. No se aceptan líneas duplicadas ni cantidades inválidas.
5. El total se calcula con los importes de la cabecera y las líneas.
6. `POST /api/Purchasing` registra la compra; `PUT` actualiza una compra todavía editable.

### 8.2 Bandeja y estados

La bandeja usa paginación y filtrado server-side por proveedor/documento, fecha y estado.

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Confirmed: Confirmar compra
    Pending --> Cancelled: Cancelar
    Confirmed --> Received: Completar recepción
    Confirmed --> Cancelled: Cancelar si las reglas lo permiten
    Received --> [*]
    Cancelled --> [*]
```

- `POST /api/Purchasing/{id}/confirm` deja la compra disponible para recepción.
- `DELETE /api/Purchasing/{id}` cancela lógicamente la compra.
- La confirmación es idempotente/controlada: solicitudes duplicadas no deben producir dos transiciones.
- Una compra con recepción ya registrada no se edita ni se elimina físicamente.

## 9. Entrada de mercadería e inventario

1. `/receiving` consulta `GET /api/Receiving/pending-purchases`.
2. Solo aparecen compras confirmadas con cantidades pendientes.
3. El usuario selecciona la compra, cantidades recibidas y bóveda destino por línea.
4. `POST /api/Receiving` vuelve a validar compra, artículos, bóvedas y cantidades acumuladas.
5. Se crea `GoodsReceipt` con sus líneas.
6. Se crea o incrementa `ItemStock` en la bóveda indicada.
7. Cuando todo fue recibido, la compra pasa a `Received`.

La recepción y los movimientos de stock se guardan en una transacción. `ItemStock` usa control optimista de concurrencia; una modificación simultánea produce conflicto y no deja una recepción parcial.

## 10. Bóvedas

1. `/vaults` administra ubicaciones físicas de inventario.
2. Cada bóveda tiene tipo, nombre y estado.
3. El nombre debe ser único.
4. Las existencias se consultan agregadas por bóveda.
5. La baja mediante `DELETE` es lógica; el historial de stock se conserva.
6. Una bóveda inactiva deja de estar disponible en nuevas operaciones.

## 11. Materias primas

1. `/raw-materials` obtiene gemas y metales junto con sus catálogos.
2. El usuario filtra por texto, tipo, estado y disponibilidad.
3. Una gema se registra con subcategoría, claridad y corte.
4. Un metal se registra con subcategoría y pureza.
5. El alta crea el artículo base y su especialización de gema o metal.
6. Estos artículos se utilizan en compras, existencias y recetas de producto.

Las consultas de selección solo ofrecen materias primas activas y compatibles con el tipo de espacio requerido.

## 12. Tipos de espacio y productos

### 12.1 Tipos de espacio

Los tipos de espacio definen qué clase de material puede ocupar una posición de la receta de un producto, por ejemplo metal o gema. Se crean, editan y desactivan lógicamente desde `/slot-types`.

### 12.2 Producto y receta

1. `/products` crea o edita un producto terminado.
2. Se seleccionan tipo, subtipo, colección y demás datos comerciales.
3. La receta se arma con uno o más espacios.
4. Cada espacio determina el tipo de espacio, materia prima, peso y unidad.
5. La API valida compatibilidad y referencias activas.
6. Producto, receta e imágenes nuevas se guardan en una sola solicitud multipart.

### 12.3 Imágenes

1. El frontend envía una o varias imágenes en el alta o edición.
2. La API valida formato y límites.
3. El archivo se sube a S3; en desarrollo puede utilizar MinIO mediante la misma API compatible.
4. SQL Server almacena metadatos, orden, clave del objeto y cuál es la imagen principal.
5. La primera imagen se establece como principal cuando corresponde.
6. La eliminación borra el objeto y actualiza los metadatos; si era la principal, otra imagen ocupa ese lugar.
7. Si el proveedor de almacenamiento falla, la operación devuelve error y evita dejar referencias inconsistentes.

## 13. Fabricación

1. `/manufacturing` lista órdenes con paginación y filtros server-side por producto, bóveda y estado.
2. El usuario crea una orden indicando producto, cantidad, bóveda destino y existencias concretas para cubrir la receta.
3. La orden nace en estado `Pending`; mientras permanezca allí pueden modificarse sus asignaciones.
4. Al confirmar, la API vuelve a comprobar cantidades y versiones de stock.
5. En una transacción descuenta materias primas, incrementa el stock del producto terminado y cambia el estado de la orden.
6. La cancelación lógica conserva la trazabilidad.

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Confirmed: Confirmar
    Pending --> Cancelled: Cancelar
    Confirmed --> [*]
    Cancelled --> [*]
```

Ante falta de stock, versión concurrente o doble confirmación, no se realizan movimientos parciales.

## 14. Precios

1. `/pricing` lista existencias vendibles, su producto y precio actual.
2. El administrador busca y filtra la bandeja.
3. `PUT /api/Pricing/item-stocks` asigna o actualiza importe y moneda para una existencia concreta.
4. Solo las existencias activas, con stock y precio vigente son publicables en la tienda.

El precio pertenece a `ItemStock`, porque una unidad vendible corresponde a un producto existente en una ubicación, no a una materia prima genérica.

## 15. Ventas de backoffice

### 15.1 Consulta

`/sales` presenta indicadores, búsqueda por cliente o documento, filtros de fecha y estado, paginación server-side y detalle separado en cliente, comprobante y artículos.

### 15.2 Registro

1. El operador selecciona existencias de productos terminados con stock.
2. Ingresa cliente, documento, tipo de comprobante y cantidades.
3. El frontend muestra el resumen y total antes de confirmar.
4. `POST /api/Sales` vuelve a leer precios y stock desde la base de datos.
5. En una transacción registra venta y líneas, descuenta inventario y crea el comprobante electrónico pendiente.
6. La respuesta devuelve el identificador de la venta; la emisión fiscal continúa en segundo plano.

La concurrencia se controla con versiones de stock y transacciones. Dos solicitudes simultáneas no pueden vender válidamente la misma última existencia.

## 16. Facturación electrónica y Nubefact

### 16.1 Bandeja

`/billing` consulta comprobantes con filtros server-side por cliente, documento, serie/número, fecha y estado. Los estados normalizados son `Pending`, `Processing`, `Accepted` y `Rejected`.

### 16.2 Emisión

1. Registrar una venta crea un comprobante `Pending` con sus líneas y datos del cliente.
2. Un servicio interno toma comprobantes pendientes.
3. La toma atómica cambia uno de `Pending` a `Processing`, evitando que dos ejecuciones procesen el mismo documento.
4. El correlativo se asigna dentro del flujo protegido de base de datos.
5. El worker procesa los envíos de manera secuencial.
6. Nubefact responde con aceptación o rechazo y referencias del documento.
7. La respuesta se guarda y el estado cambia a `Accepted` o `Rejected`.

La exclusión no depende únicamente de que el worker sea secuencial: la transición atómica en base de datos protege también frente a múltiples instancias del backend. Los accesos de negocio se realizan mediante EF Core.

En sandbox el proveedor simula o utiliza las credenciales de prueba configuradas. En producción, URL y token deben llegar mediante secretos, nunca desde el repositorio.

## 17. Tienda: catálogo y carrito

1. La tienda carga productos y gemas desde los endpoints públicos de catálogo.
2. Se puede alternar catálogo, categoría y búsqueda.
3. El detalle de producto se resuelve desde la URL y muestra imágenes, atributos, precio y disponibilidad.
4. Agregar al carrito conserva `ItemStockId`, nombre, cantidad, precio y moneda.
5. El carrito se persiste localmente en el navegador.
6. Antes de pagar, el backend vuelve a validar precio, moneda y stock; los valores del navegador nunca son la fuente de verdad.

## 18. Cuenta de cliente de la tienda

### 18.1 Registro y verificación

1. El cliente registra nombre, apellido, correo y contraseña.
2. La API crea un usuario con rol `Customer` y token de verificación.
3. Resend envía el enlace de verificación cuando está configurado.
4. `POST /api/store/auth/verify-email` activa/verifica la cuenta con el token válido.

### 18.2 Login y recuperación

- `POST /api/store/auth/login` autentica al cliente y devuelve su sesión para la tienda.
- `POST /api/store/auth/forgot-password` genera y envía un token temporal.
- `POST /api/store/auth/reset-password` valida el token y cambia la contraseña.
- Los endpoints públicos de autenticación tienen rate limiting.

## 19. Checkout e Izipay

```mermaid
sequenceDiagram
    participant C as Cliente
    participant T as Tienda
    participant A as API
    participant I as Izipay
    participant D as SQL Server

    C->>T: Confirma carrito y datos
    T->>A: POST /store/checkout
    A->>D: Revalida cliente, stock y precios
    A->>D: Crea intento de pago
    A->>I: Solicita token de pago
    I-->>T: Sesión embebida
    C->>I: Autoriza tarjeta
    I->>A: IPN / notification
    A->>D: Registra venta y descuenta stock
    T->>A: GET /store/checkout/{transactionId}
    A-->>T: processing o paid
```

Reglas principales:

- El checkout requiere un cliente autenticado y verificado según las reglas de cuenta.
- Se aceptan boleta con DNI o factura con RUC y dirección de facturación válida.
- La API calcula el importe usando precios persistidos.
- Cada intento tiene un `transactionId` y referencia única.
- La notificación de Izipay es la confirmación autoritativa; el frontend no crea la venta por sí mismo.
- Notificaciones duplicadas se procesan de forma idempotente para no duplicar ventas ni descuentos de stock.
- La tienda consulta el estado hasta obtener `paid`; entonces muestra número de venta y total.
- El endpoint de checkout tiene rate limiting.

## 20. Libro de Reclamaciones

### 20.1 Registro público

1. El consumidor abre el Libro de Reclamaciones desde la tienda.
2. Completa identidad, contacto, bien contratado, monto, tipo legal, detalle y pedido.
3. Si es menor de edad, se exigen los datos del representante.
4. `POST /api/Complaints` valida y registra la hoja.
5. Se asigna un código como `DLS-año-correlativo`.
6. El sistema devuelve el código y puede enviar la constancia por correo.

### 20.2 Seguimiento

El consumidor consulta `GET /api/Complaints/track` usando código y documento. Solo recibe la información de seguimiento asociada a esa combinación.

### 20.3 Gestión interna

1. `/complaints` requiere `complaints:manage`.
2. La bandeja filtra y pagina en servidor por consumidor, tipo y estado.
3. Un usuario autorizado registra la respuesta mediante `PUT /api/Complaints/{id}/response`.
4. Puede cambiar el estado mediante `PUT /api/Complaints/{id}/status`.
5. Las respuestas y cambios pueden generar notificaciones por correo.
6. Se conserva el historial legal; el reclamo no se elimina físicamente.

Los tipos `Claim`/`Complaint` y `Product`/`Service` son valores legales fijos. Los estados operativos sí son datos normalizados.

## 21. Bajas lógicas y consultas

Los endpoints `DELETE` se conservan por compatibilidad REST, pero en entidades maestras y operativas ejecutan acciones de dominio como `Deactivate` o `Cancel`.

- `IsActive = false` conserva relaciones, auditoría e histórico.
- Las bandejas de operación normal filtran entidades inactivas.
- Un detalle histórico puede incluir el nombre de una entidad actualmente inactiva.
- Compras y fabricación se cancelan mediante estado, no borrando filas.
- Recepciones, ventas, facturas, pagos y reclamos son trazabilidad transaccional y no se eliminan físicamente.

## 22. Filtros y paginación

Las bandejas de crecimiento continuo procesan filtros y paginación en el servidor:

| Bandeja | Filtros principales |
|---|---|
| Ventas | Cliente, documento, comprobante, fecha y estado. |
| Facturación electrónica | Cliente, documento, serie/número, fecha y estado. |
| Compras | Proveedor, documento, fecha y estado. |
| Reclamos | Consumidor, tipo y estado. |
| Fabricación | Producto, bóveda y estado. |

El frontend reinicia a la primera página cuando cambia un filtro. La búsqueda normaliza espacios y separadores relevantes para que series como `B001-0` sean consultables.

## 23. Manejo transversal de errores

- `400`: solicitud o validación incorrecta.
- `401`: sesión ausente o expirada; se intenta refresh cuando corresponde.
- `403`: usuario autenticado sin permiso.
- `404`: recurso inexistente o no visible para el actor.
- `409`: duplicado, transición inválida o conflicto de concurrencia.
- `422`: regla de negocio no satisfecha, cuando aplica.
- `502`: proveedor externo respondió incorrectamente.
- `503`: integración deshabilitada o sin configuración.
- `500`: error inesperado, registrado por la API sin exponer secretos.

Los formularios muestran errores de validación y las bandejas distinguen carga, vacío, error y resultado.

## 24. Auditoría, transacciones y concurrencia

- Las entidades auditables registran creación/modificación y usuario cuando corresponde.
- Recepción, fabricación, ventas y confirmaciones críticas agrupan sus cambios en transacciones.
- El stock usa `RowVersion` para detectar escrituras concurrentes.
- Confirmaciones duplicadas validan el estado actual antes de aplicar movimientos.
- La emisión electrónica reclama atómicamente cada trabajo pendiente.
- Los webhooks de pago usan referencias únicas para evitar reprocesamiento.

## 25. Dependencias de configuración

| Área | Configuración esperada |
|---|---|
| Base de datos | `ConnectionStrings__Database` |
| JWT | `Jwt__Secret`, emisor, audiencia y expiraciones |
| Imágenes | bucket, región/endpoint y credenciales o rol IAM de S3 |
| Correos | API key y remitente de Resend |
| Facturación | URL, token, RUC y modo sandbox de Nubefact |
| Pagos | merchant code, claves, URLs e IPN de Izipay |
| Frontends | URL pública de API y orígenes CORS |

Las credenciales deben suministrarse mediante variables de entorno, secretos de despliegue o roles IAM. No deben almacenarse en archivos versionados ni incorporarse a imágenes Docker.

## 26. Recorrido operativo completo

El ciclo principal del negocio es:

```mermaid
flowchart LR
    A[Maestros y proveedores] --> B[Compra pendiente]
    B --> C[Compra confirmada]
    C --> D[Entrada de mercadería]
    D --> E[Stock de materias primas]
    E --> F[Receta y orden de fabricación]
    F --> G[Stock de producto terminado]
    G --> H[Precio]
    H --> I[Catálogo de tienda / venta interna]
    I --> J[Pago o registro de venta]
    J --> K[Descuento de stock]
    J --> L[Comprobante pendiente]
    L --> M[Nubefact]
    M --> N[Aceptado o rechazado]
```

Este recorrido conecta las áreas maestras, compras, inventario, producción, comercio y cumplimiento fiscal sin duplicar el origen de precios, existencias o correlativos.
