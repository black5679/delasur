import type { CartLine } from "../types/store";
import { money, productImageSrc } from "../utils/store";

type Props = {
  open: boolean;
  cart: CartLine[];
  totalUnits: number;
  total: number;
  paymentsEnabled: boolean;
  onClose: () => void;
  onChangeQuantity: (id: number, delta: number) => void;
  onCheckout: () => void;
};

export default function CartDrawer({ open, cart, totalUnits, total, paymentsEnabled, onClose, onChangeQuantity, onCheckout }: Props) {
  return <>
    {open && <div className="cart-overlay" onClick={onClose} />}
    <aside className={open ? "cart-drawer open" : "cart-drawer"} aria-hidden={!open}>
      <div className="cart-header"><div><p className="eyebrow">Tu selección</p><h2>Bolsa ({totalUnits})</h2></div><button onClick={onClose} aria-label="Cerrar">×</button></div>
      <div className="cart-lines">
        {cart.length === 0 && <div className="empty-cart"><span>◇</span><h3>Tu bolsa está vacía</h3><p>Explora la colección y encuentra una pieza para ti.</p></div>}
        {cart.map(line => <div className="cart-line" key={line.itemStockId}>
          <img src={productImageSrc(line)} alt="" />
          <div><h3>{line.name}</h3><p>{money(line.price, line.currency ?? "PEN")}</p><div className="quantity"><button onClick={() => onChangeQuantity(line.itemStockId, -1)}>−</button><span>{line.quantity}</span><button onClick={() => onChangeQuantity(line.itemStockId, 1)}>+</button></div></div>
        </div>)}
      </div>
      {cart.length > 0 && <div className="cart-footer"><div><span>Total referencial</span><strong>{money(total)}</strong></div><button onClick={onCheckout} disabled={!paymentsEnabled}>{paymentsEnabled ? "Continuar con la compra" : "Pagos temporalmente no disponibles"}</button><small>{paymentsEnabled ? "Inicia sesión para registrar y confirmar tu pedido." : "Estamos actualizando nuestra pasarela de pago. Tu bolsa permanecerá guardada."}</small></div>}
    </aside>
  </>;
}
