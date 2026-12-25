import type { FormEvent } from "react";
import type { CartLine, CheckoutForm, CheckoutResult } from "../types/store";
import { money } from "../utils/store";

type Props = {
  open: boolean;
  bypassPaymentGateway?: boolean;
  form: CheckoutForm;
  cart: CartLine[];
  total: number;
  error: string;
  submitting: boolean;
  result: CheckoutResult | null;
  onClose: () => void;
  onSubmit: (event: FormEvent) => void;
  onFormChange: (form: CheckoutForm) => void;
  onComplete: () => void;
};

export default function CheckoutModal({ bypassPaymentGateway = false, open, form, cart, total, error, submitting, result, onClose, onSubmit, onFormChange, onComplete }: Props) {
  if (!open) return null;
  return <div className="checkout-overlay" onMouseDown={() => !submitting && onClose()}>
    <section className="checkout-dialog" role="dialog" aria-modal="true" aria-labelledby="checkout-title" onMouseDown={event => event.stopPropagation()}>
      <button className="auth-close" type="button" onClick={onClose} aria-label="Cerrar">×</button>
      {result ? <div className="checkout-success">
        <span>✓</span><p className="eyebrow">{result.paymentCollected === false ? "Venta registrada" : "Compra confirmada"}</p><h2 id="checkout-title">Gracias por tu compra</h2>
        <p>Tu venta <strong>#{result.id}</strong> fue registrada correctamente.</p>
        {result.paymentCollected === false && <p>No se realizó ningún cobro en línea.</p>}
        <p className="checkout-success-total">Total: {money(result.total)}</p>
        <button className="auth-primary" type="button" onClick={onComplete}>Volver a la tienda</button>
      </div> : <>
        <p className="eyebrow">Finalizar compra</p><h2 id="checkout-title">Datos del comprobante</h2>
        <form className="checkout-form" onSubmit={onSubmit}>
          <div className="document-options" role="radiogroup" aria-label="Tipo de comprobante">
            <label className={form.invoiceType === 2 ? "selected" : ""}><input type="radio" name="invoiceType" value="2" checked={form.invoiceType === 2} onChange={() => onFormChange({ ...form, invoiceType: 2, customerDocumentNumber: "" })} /><span>Boleta<small>DNI de 8 dígitos</small></span></label>
            <label className={form.invoiceType === 1 ? "selected" : ""}><input type="radio" name="invoiceType" value="1" checked={form.invoiceType === 1} onChange={() => onFormChange({ ...form, invoiceType: 1, customerDocumentNumber: "" })} /><span>Factura<small>RUC de 11 dígitos</small></span></label>
          </div>
          <label className="checkout-document">{form.invoiceType === 1 ? "RUC" : "DNI"}<input required inputMode="numeric" pattern={form.invoiceType === 1 ? "[0-9]{11}" : "[0-9]{8}"} maxLength={form.invoiceType === 1 ? 11 : 8} value={form.customerDocumentNumber} onChange={event => onFormChange({ ...form, customerDocumentNumber: event.target.value.replace(/\D/g, "") })} /></label>
          <div className="checkout-address-grid">
            <label className="checkout-document checkout-address">Dirección de facturación<input required maxLength={100} autoComplete="street-address" value={form.street} onChange={event => onFormChange({ ...form, street: event.target.value })} /></label>
            <label className="checkout-document">Teléfono<input required inputMode="tel" pattern="[0-9]{9,15}" maxLength={15} autoComplete="tel" value={form.phoneNumber} onChange={event => onFormChange({ ...form, phoneNumber: event.target.value.replace(/\D/g, "") })} /></label>
            <label className="checkout-document">Ciudad<input required maxLength={50} autoComplete="address-level2" value={form.city} onChange={event => onFormChange({ ...form, city: event.target.value })} /></label>
            <label className="checkout-document">Región<input required maxLength={50} autoComplete="address-level1" value={form.state} onChange={event => onFormChange({ ...form, state: event.target.value })} /></label>
            <label className="checkout-document">Código postal<input required inputMode="numeric" pattern="[0-9]{5}" maxLength={5} autoComplete="postal-code" value={form.postalCode} onChange={event => onFormChange({ ...form, postalCode: event.target.value.replace(/\D/g, "") })} /></label>
          </div>
          <div className="checkout-summary"><h3>Resumen del pedido</h3>{cart.map(line => <div key={line.itemStockId}><span>{line.name} × {line.quantity}</span><strong>{money((line.price ?? 0) * line.quantity, line.currency ?? "PEN")}</strong></div>)}<div className="checkout-total"><span>Total</span><strong>{money(total)}</strong></div></div>
          {error && <div className="auth-error" role="alert">{error}</div>}
          {!bypassPaymentGateway && <div id="izipay-payment-form" className={submitting ? "izipay-payment-form visible" : "izipay-payment-form"} aria-live="polite">{submitting && <p>Estamos cargando el formulario seguro de pago...</p>}</div>}
          {bypassPaymentGateway && submitting && <p role="status">Registrando venta...</p>}
          {!submitting && <button className="auth-primary">{bypassPaymentGateway ? "Registrar venta" : "Continuar al pago"}</button>}
          {bypassPaymentGateway ? <small className="checkout-note">Se registrará la venta sin realizar un cobro en línea.</small> : <small className="checkout-note">El formulario seguro de Izipay se muestra dentro de esta ventana y acepta tarjetas de débito y crédito. La venta se confirma únicamente después de la autorización.</small>}
        </form>
      </>}
    </section>
  </div>;
}
