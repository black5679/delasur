# Flujos actuales

Este documento describe los flujos de negocio disponibles en la API y el backoffice. Refleja el comportamiento actual del cÃ³digo, incluyendo validaciones y permisos.

## 1. AutenticaciÃ³n

1. El usuario envÃ­a correo y contraseÃ±a a `POST /api/users/login`.
2. El sistema busca el usuario por correo y verifica el hash de contraseÃ±a.
3. Si las credenciales son vÃ¡lidas, devuelve un JWT.
4. El backoffice guarda el token en la cookie `_DELASUR_AUTH_KEY_` y lo envÃ­a como `Authorization: Bearer <token>` en solicitudes posteriores.
5. Una respuesta `401` elimina la cookie y redirige a `/sign-in`.

## 2. Registro de usuarios y roles

1. El primer registro enviado a `POST /api/Users/register` crea un usuario con rol `Admin`.
2. Cuando ya existe al menos un usuario, solo un `Admin` autenticado puede registrar nuevos usuarios.
3. Los registros posteriores crean usuarios con rol `Operator`.
4. No se permiten correos duplicados.

### Permisos

| AcciÃ³n | Admin | Operator |
|---|---:|---:|
| Gestionar usuarios | SÃ­ | No |
| Gestionar compras | SÃ­ | SÃ­ |
| Registrar recepciÃ³n | SÃ­ | SÃ­ |
| Consultar gemas | SÃ­ | SÃ­ |
| Registrar gemas | SÃ­ | No |

Los permisos se resuelven desde el rol persistido del usuario en cada solicitud autorizada.

## 3. Compras

1. Un usuario autorizado registra una compra mediante `POST /api/Purchasing` y selecciona un proveedor activo de `GET /api/Suppliers`.
2. La cabecera conserva fecha, comprobante, moneda y tipo de cambio, condición de pago, vencimiento, entrega estimada, estado, observaciones y ajustes monetarios.
3. El total se calcula como `subtotal - descuento + IGV + otros costos`.
4. La solicitud exige al menos un Ã­tem; cada Ã­tem debe tener identificador vÃ¡lido, nombre, dimensiones y quilataje no negativos, cantidad positiva y precio no negativo.
5. No se permiten `ItemId` repetidos dentro de una compra.
6. Las operaciones de listado, detalle, actualizaciÃ³n y eliminaciÃ³n requieren permiso de compras.
7. Una compra que ya tiene recepciones no puede actualizarse ni eliminarse.

## 4. RecepciÃ³n e inventario

1. Un usuario con permiso de recepciÃ³n envÃ­a `POST /api/Receiving` con la compra y los Ã­tems recibidos.
2. La solicitud valida que exista la compra, que haya Ã­tems, que no haya `ItemId` repetidos y que cantidades, precios e identificadores sean vÃ¡lidos.
3. Cada bÃ³veda indicada debe existir.
4. Cada Ã­tem recibido debe existir en la compra.
5. La cantidad recibida, sumada a recepciones anteriores de la misma compra e Ã­tem, no puede superar la cantidad comprada.
6. Se crea el comprobante con sus `GoodsReceiptItem` y se actualiza o crea el `ItemStock` de la bÃ³veda.
7. Comprobante e inventario se guardan en una misma transacciÃ³n.
8. `ItemStock` usa `RowVersion`; ante una actualizaciÃ³n concurrente, la API devuelve `409 Conflict`.
9. La bóveda y distribución física se definen únicamente en este flujo, no en la compra.

### Gestión de bóvedas

- `GET /api/Vaults` lista todas las bóvedas e incluye tipo, estado y existencias agregadas.
- `GET /api/Vaults/types` entrega los tipos disponibles para formularios.
- `POST`, `PUT` y `DELETE /api/Vaults` administran las bóvedas con el permiso `vaults:manage`.
- El nombre de la bóveda es único. Una bóveda con historial de inventario no puede eliminarse; debe marcarse inactiva.

## Proveedores

- `/api/Suppliers` expone listado, detalle, creación, actualización y eliminación.
- El tipo y número de documento forman una identidad única.
- Un proveedor asociado a compras no puede eliminarse; puede marcarse inactivo.

## Fabricación y productos

- `/api/Products` administra el catálogo de productos terminados. Un producto con inventario u órdenes asociadas no puede eliminarse; puede desactivarse.
- Una orden de fabricación nace en `Draft` con producto, cantidad, bóveda destino y existencias concretas de materias primas.
- `POST /api/Manufacturing/{id}/submit` pasa el borrador a `Pending` sin descontar inventario.
- `POST /api/Manufacturing/{id}/confirm` vuelve a validar todas las existencias y, dentro de una transacción, descuenta materias primas, ingresa el producto terminado y cambia la orden a `Confirmed`.
- Las órdenes pendientes o confirmadas no se pueden editar ni eliminar. Si el stock cambió mientras estaban pendientes, la confirmación devuelve conflicto sin realizar movimientos parciales.

## 5. Materias primas

### Gemas

- `GET /api/RawMaterials/gems`: lista las gemas para el backoffice y requiere permiso de lectura.
- `POST /api/RawMaterials/register-gem`: registra una gema y requiere permiso de administraciÃ³n de materias primas.

El backoffice consume el listado desde `rawMaterialsApi.getGems()`.

## 6. FacturaciÃ³n electrÃ³nica sandbox

1. Un `Admin` envÃ­a `POST /api/Billing/invoices` con tipo de comprobante, serie, nÃºmero, cliente, total e IGV.
2. La configuraciÃ³n de desarrollo usa datos de ejemplo de Nubefact y `UseSandbox=true`.
3. El adaptador simula una aceptaciÃ³n, guarda el comprobante y devuelve una referencia de documento sandbox.
4. No se realiza ninguna llamada a Nubefact, SUNAT u OSE mientras el sandbox estÃ© habilitado.
5. With `UseSandbox=false`, the adapter sends the Nubefact JSON POST with the raw token in `Authorization` and processes the SUNAT response. Route and token must be stored as secrets; development values are nonfunctional placeholders.
6. The current endpoint sends one generic item because no sales flow with line details exists yet. Before production, connect it to a real sale and send every item, unit, price, discount, and complete customer data.

## 7. CatÃ¡logo

- `GET /api/Catalog`: devuelve el catÃ¡logo bÃ¡sico de Ã­tems.
- El backoffice lo consume desde `productsApi` usando la ruta `/catalog`.

## 8. Backoffice

| Ruta | Estado |
|---|---|
| `/sign-in` | Login funcional |
| `/dashboard` | Vista base sin indicadores operativos |
| `/users` | Listado de usuarios |
| `/purchasing` | CRUD de compras |
| `/vaults` | Vista base pendiente de CRUD |

La UI de recepciÃ³n y el mantenimiento completo de materias primas aÃºn no estÃ¡n expuestos como flujos visuales completos.

## 9. ValidaciÃ³n automatizada

Las pruebas actuales se dividen en:

- `DeLaSur.Domain.Tests`: invariantes de roles e incremento de stock.
- `DeLaSur.Application.Tests`: registro de usuarios, roles, validaciÃ³n de bÃ³vedas y lÃ­mites de recepciÃ³n, usando SQLite en memoria.

Ejecutar todas las pruebas desde `de-la-sur-backend` con `dotnet test DeLaSur.slnx`.



