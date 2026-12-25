# Arquitectura y mantenimiento

## Responsabilidades

- **Api**: rutas, autorización, límites HTTP, lectura de formularios/archivos y traducción de resultados a HTTP.
- **Application**: comandos, consultas, reglas de los casos de uso y coordinación transaccional. Sus handlers pasan por los decoradores de validación y logging registrados en DI.
- **Domain**: entidades y reglas de dominio; depende únicamente de SharedKernel.
- **Infrastructure**: persistencia, almacenamiento, correo y proveedores externos. Implementa las interfaces declaradas en Application.

Las referencias de proyecto son `Api → Infrastructure → Application → Domain → SharedKernel`.
Api también consume los contratos de Application. Application utiliza EF Core mediante
`IApplicationDbContext`; este acoplamiento existente es una decisión explícita del proyecto.

Los flujos de checkout y notificación de pago están en `Application/Store`.
La configuración y protocolo Izipay están en `Infrastructure/Payments`.
Los casos de uso de cuentas están en `Application/Users`; la construcción de correos y
enlaces está en `Infrastructure/Email/StoreAccountEmailSender`.

## Productos e imágenes

`CreateProductWithImagesCommand` y `UpdateProductWithImagesCommand` coordinan los handlers
de producto e imagen. Comparten un `ProductImageMutationScope` scoped por petición:

1. Abren una transacción de base de datos.
2. Registran las nuevas cargas y difieren las eliminaciones físicas.
3. Si falla una operación antes del commit, revierten la base de datos y eliminan las nuevas cargas.
4. Después de confirmar la base de datos, eliminan los archivos que dejaron de estar referenciados.

Los handlers individuales de carga y eliminación usan el mismo mecanismo cuando se invocan
sin un comando compuesto. No se deben abrir transacciones externas alrededor de estos handlers.

**Límite operativo:** SQL y almacenamiento no comparten una transacción distribuida. La limpieza
es compensatoria, no una cola persistente. Si falla la eliminación física se registra el evento
`ProductImageCleanupFailed` con la clave. Debe reintentarse tras comprobar que la clave no aparece
en `ProductImages.StorageKey`. Un cierre abrupto del proceso puede dejar archivos huérfanos.
Si el resultado del commit es incierto, se conservan las cargas para evitar borrar archivos que
podrían estar referenciados. Un outbox y un reconciliador serían necesarios para limpieza automática
durable; esta mejora no añade tablas ni migraciones.

## Frontends

Las compras nuevas se guardan siempre como `Pending` (ID 1). El campo `Status` del contrato
de registro se conserva por compatibilidad, pero no determina el estado inicial. El formulario
muestra Pendiente sin permitir cambiarlo durante la creación. Las compras existentes conservan
su estado; únicamente las confirmadas con cantidades pendientes aparecen en Entrada de mercadería.

Cada variante de compra se identifica por `ItemId + Length + Width + Height + Carat`.
Crear y editar permiten repetir el artículo con una variante diferente; precio y cantidad no
distinguen variantes. Las medidas y quilates admiten hasta dos decimales, coherentes con el stock.
El precio, la unidad de medida y la bóveda no forman parte de esta clave; no se introducen
conversiones automáticas de unidades.

El listado de compras por recibir devuelve `purchaseItemId`, las medidas, quilates y símbolo de
unidad de cada línea. El formulario usa ese identificador para distribuir cada variante entre
bóvedas. El registro de recepción acepta `purchaseItemId` junto con `itemId` y verifica que ambos
pertenezcan a la compra. Los clientes anteriores pueden omitirlo solo si el artículo tiene una
única línea; las solicitudes ambiguas se rechazan. Las cantidades recibidas históricamente se
agrupan por la misma clave de variante, utilizando los campos ya persistidos en la recepción.
Este cambio no necesita migraciones ni modifica las recepciones existentes.

- Backoffice: las rutas activas están en `src/routes/index.tsx`; los clientes HTTP en `helpers/api`.
- Tienda: `App.tsx` compone las pantallas; `Storefront` presenta el catálogo; `useStoreAuth` y
  `useStoreCheckout` encapsulan sus respectivos flujos. No conservar copias de JSX desactivadas
  mediante condiciones constantes ni componentes duplicados sin consumidores.

## Verificación

```powershell
dotnet test de-la-sur-backend/DeLaSur.slnx --no-restore --disable-build-servers -m:1
npm --prefix de-la-sur-store test
npm --prefix de-la-sur-store run build
npm --prefix de-la-sur-backoffice test
npm --prefix de-la-sur-backoffice run build
npm --prefix de-la-sur-backoffice run lint
```

Las pruebas de imágenes cubren rollback, compensación de cargas y fallos de eliminación física.
Las pruebas de tienda cubren el cálculo de importes en el servidor, aislamiento del estado de pago
por cliente, verificación de correo y caducidad/consumo de tokens de recuperación.
Las pruebas automatizadas usan SQLite y dobles de proveedores; no sustituyen una prueba de
integración contra SQL Server, S3 e Izipay configurados.


### Registro de ventas sin pasarela

`StoreCheckout:BypassPaymentGateway` (por defecto `false`) permite registrar la venta desde la tienda sin llamar a Izipay. Puede establecerse en `de-la-sur-backend/src/DeLaSur.Api/appsettings.json` o mediante `StoreCheckout__BypassPaymentGateway=true` en el entorno del API.

| BypassPaymentGateway | Izipay:Enabled | Checkout |
| --- | --- | --- |
| true | cualquiera | Registra la venta sin cobro en línea |
| false | true | Usa Izipay; confirma tras autorización |
| false | false | No permite finalizar compras |

La opción es del servidor, no un parámetro que pueda enviar el comprador. No hay registro automático sin cobro cuando falla Izipay. Se conserva la validación de cliente, documento, precios y stock; el registro descuenta existencias y genera el comprobante pendiente de emisión según el flujo de ventas existente. No se crea intento ni referencia de pago. La configuración de emisión electrónica es independiente.

`GET /api/store/payments/status` conserva `enabled` para Izipay y añade `checkoutEnabled` y `bypassPaymentGateway`. En modo sin pasarela, `POST /api/store/checkout` devuelve `status: registered`, `id`, `total`, `invoiceId` e `invoiceStatus`; la tienda confirma «Venta registrada» sin mostrar el formulario de Izipay ni afirmar que hubo un cobro.


### Confirmación de comprobantes en Nubefact

Una respuesta sin aceptación y sin código y descripción de rechazo conserva el comprobante en `Pending`. El proceso consulta los documentos que ya tienen `ProviderDocumentReference` mediante `consultar_comprobante` usando tipo, serie y número; no los vuelve a emitir. Conserva la referencia cuando la consulta falla o no devuelve un enlace. Los pendientes se revisan con un intervalo mínimo de un minuto entre intentos y orden por última actualización para evitar bloquear la cola. Un fallo HTTP temporal de consulta no implica rechazo del comprobante. La aceptación solo se registra cuando Nubefact devuelve `aceptada_por_sunat: true`.
