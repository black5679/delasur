import type { StoreSession } from "../types/store";

type Props = {
  menuOpen: boolean;
  session: StoreSession | null;
  totalUnits: number;
  onToggleMenu: () => void;
  onCloseMenu: () => void;
  onHome: () => void;
  onAccount: () => void;
  onCart: () => void;
};

export default function StoreHeader({ menuOpen, session, totalUnits, onToggleMenu, onCloseMenu, onHome, onAccount, onCart }: Props) {
  return <>
    <div className="announcement">Envío gratuito en Lima por compras mayores a S/ 500</div>
    <header className="header">
      <button className="icon-button mobile-only" onClick={onToggleMenu} aria-label="Abrir menú">☰</button>
      <a href="/" className="brand" onClick={event => { event.preventDefault(); onHome(); }}><span>DE LA SUR</span><small>JOYERÍA</small></a>
      <nav className={menuOpen ? "nav open" : "nav"}>
        <a href="#coleccion" onClick={onCloseMenu}>Colección</a>
        <a href="#historia" onClick={onCloseMenu}>Nuestra historia</a>
        <a href="#servicios" onClick={onCloseMenu}>Servicios</a>
      </nav>
      <div className="store-actions">
        <button className="account-button" onClick={onAccount} aria-label={session ? "Ver cuenta" : "Iniciar sesión"}>
          <span className="account-icon">○</span><span>{session?.name ?? "Ingresar"}</span>
        </button>
        <button className="cart-button" onClick={onCart} aria-label="Abrir carrito"><span>Bolsa</span><b>{totalUnits}</b></button>
      </div>
    </header>
  </>;
}
