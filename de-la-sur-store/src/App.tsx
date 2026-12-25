import { useStoreCheckout } from "./hooks/useStoreCheckout";
import { useStoreAuth } from "./hooks/useStoreAuth";
import { useEffect, useMemo, useState } from "react";
import Storefront from "./components/Storefront";
import ProductDetail from "./ProductDetail";
import AuthModal from "./components/AuthModal";
import CartDrawer from "./components/CartDrawer";
import CheckoutModal from "./components/CheckoutModal";
import StoreFooter from "./components/StoreFooter";
import StoreHeader from "./components/StoreHeader";
import ComplaintsBook from "./components/ComplaintsBook";
import type { CartLine, CatalogItem, Category } from "./types/store";
import { API_URL, categoryOf, loadCatalog, productIdFromPath, readCart } from "./utils/store";


function App() {
  const [products, setProducts] = useState<CatalogItem[]>([]);
  const [gems, setGems] = useState<CatalogItem[]>([]);
  const [catalogType, setCatalogType] = useState<"product" | "gem">("product");
  const [cart, setCart] = useState<CartLine[]>(readCart);
  const [category, setCategory] = useState<Category>("Todos");
  const [query, setQuery] = useState("");
  const [loading, setLoading] = useState(true);
  const [catalogError, setCatalogError] = useState(false);
  const [bypassPaymentGateway, setBypassPaymentGateway] = useState(false);
  const [paymentsEnabled, setPaymentsEnabled] = useState(false);
  const [cartOpen, setCartOpen] = useState(false);
  const [menuOpen, setMenuOpen] = useState(false);
  const { session, setSession, authOpen, setAuthOpen, authMode, setAuthMode, authForm, setAuthForm,
    authError, setAuthError, authSubmitting, openAuth, submitAuth, logout } = useStoreAuth();
  const { checkoutOpen, setCheckoutOpen, checkoutForm, setCheckoutForm, checkoutError,
    checkoutSubmitting, checkoutResult, checkout, submitCheckout } = useStoreCheckout({
      session, setSession, cart, setCart, paymentsEnabled, setCartOpen, openAuth,
    });
  const [selectedItemId, setSelectedItemId] = useState<number | null>(productIdFromPath);
  const [complaintsOpen, setComplaintsOpen] = useState(false);

  useEffect(() => {
    Promise.all([
      loadCatalog("/api/Catalog/products", "product"),
      loadCatalog("/api/Catalog/gems", "gem"),
      fetch(`${API_URL}/api/store/payments/status`).then(response => response.ok ? response.json() as Promise<{ enabled: boolean; checkoutEnabled?: boolean; bypassPaymentGateway?: boolean }> : { enabled: false, checkoutEnabled: false, bypassPaymentGateway: false }),
    ])
      .then(([productData, gemData, paymentStatus]) => { setProducts(productData); setGems(gemData); setPaymentsEnabled(paymentStatus.checkoutEnabled ?? paymentStatus.enabled); setBypassPaymentGateway(paymentStatus.bypassPaymentGateway ?? false); })
      .catch(() => setCatalogError(true))
      .finally(() => setLoading(false));
  }, []);

  useEffect(() => localStorage.setItem("dls-cart", JSON.stringify(cart)), [cart]);

  useEffect(() => {
    const handleNavigation = () => setSelectedItemId(productIdFromPath());
    window.addEventListener("popstate", handleNavigation);
    return () => window.removeEventListener("popstate", handleNavigation);
  }, []);

  const items = useMemo(() => [...products, ...gems], [products, gems]);
  const currentCatalog = catalogType === "product" ? products : gems;
  const filtered = useMemo(() => currentCatalog.filter(item => {
    const matchesCategory = category === "Todos" || categoryOf(item.name) === category;
    const term = query.trim().toLowerCase();
    const matchesQuery = !term || `${item.name} ${item.description ?? ""}`.toLowerCase().includes(term);
    return matchesCategory && matchesQuery;
  }), [category, currentCatalog, query]);

  const selectedItem = items.find(item => item.itemStockId === selectedItemId) ?? null;
  const relatedItems = selectedItem ? items.filter(item => item.catalogType === selectedItem.catalogType && item.itemStockId !== selectedItem.itemStockId).slice(0, 3) : [];
  const totalUnits = cart.reduce((total, line) => total + line.quantity, 0);
  const total = cart.reduce((sum, line) => sum + (line.price ?? 0) * line.quantity, 0);

  const addToCart = (item: CatalogItem, quantity = 1) => {
    setCart(current => {
      const existing = current.find(line => line.itemStockId === item.itemStockId);
      return existing
        ? current.map(line => line.itemStockId === item.itemStockId
          ? { ...line, quantity: Math.min(line.quantity + quantity, line.availableQuantity) }
          : line)
        : [...current, { ...item, quantity: Math.min(quantity, item.availableQuantity) }];
    });
    setCartOpen(true);
  };

  const changeQuantity = (id: number, delta: number) => setCart(current => current
    .map(line => line.itemStockId === id
      ? { ...line, quantity: Math.max(0, Math.min(line.availableQuantity, line.quantity + delta)) }
      : line)
    .filter(line => line.quantity > 0));

  const openProduct = (item: CatalogItem) => {
    window.history.pushState({}, "", `/producto/${item.itemStockId}`);
    setSelectedItemId(item.itemStockId);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const showCollection = () => {
    window.history.pushState({}, "", "/");
    setSelectedItemId(null);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  return (
    <div className="store-shell">
      <StoreHeader menuOpen={menuOpen} session={session} totalUnits={totalUnits} onToggleMenu={() => setMenuOpen(value => !value)} onCloseMenu={() => setMenuOpen(false)} onHome={showCollection} onAccount={openAuth} onCart={() => setCartOpen(true)} />

      <main>
        {selectedItemId !== null ? (
          <ProductDetail key={selectedItemId} item={selectedItem} loading={loading} related={relatedItems} onBack={showCollection} onSelect={openProduct} onAdd={addToCart} />
        ) : <Storefront catalogType={catalogType} category={category} query={query} items={filtered}
          loading={loading} error={catalogError} onCatalogTypeChange={type => { setCatalogType(type); setCategory("Todos"); }}
          onCategoryChange={setCategory} onQueryChange={setQuery} onProductOpen={openProduct} onAdd={addToCart} />}
      </main>

      <StoreFooter onHome={showCollection} onComplaints={() => setComplaintsOpen(true)} />
      <ComplaintsBook open={complaintsOpen} onClose={() => setComplaintsOpen(false)} />

      <AuthModal open={authOpen} session={session} mode={authMode} form={authForm} error={authError} submitting={authSubmitting} onClose={() => setAuthOpen(false)} onSubmit={submitAuth} onFormChange={setAuthForm} onToggleMode={() => { setAuthMode(mode => mode === "login" ? "register" : "login"); setAuthError(""); }} onForgotPassword={() => { setAuthMode("forgot-password"); setAuthError(""); }} onLogout={logout} />
      <CheckoutModal bypassPaymentGateway={bypassPaymentGateway} open={checkoutOpen} form={checkoutForm} cart={cart} total={total} error={checkoutError} submitting={checkoutSubmitting} result={checkoutResult} onClose={() => setCheckoutOpen(false)} onSubmit={submitCheckout} onFormChange={setCheckoutForm} onComplete={() => { setCheckoutOpen(false); showCollection(); }} />
      <CartDrawer open={cartOpen} cart={cart} totalUnits={totalUnits} total={total} paymentsEnabled={paymentsEnabled} onClose={() => setCartOpen(false)} onChangeQuantity={changeQuantity} onCheckout={checkout} />
    </div>
  );
}

export default App;

