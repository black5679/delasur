import { type Dispatch, type FormEvent, type SetStateAction, useEffect, useState } from "react";
import type { CartLine, CheckoutForm, CheckoutResult, IzipaySession, RegisteredSale, PaymentStatus, StoreSession } from "../types/store";
import { API_URL, loadPaymentScript } from "../utils/store";

const emptyCheckoutForm: CheckoutForm = { invoiceType: 2, customerDocumentNumber: "", phoneNumber: "", street: "", city: "Lima", state: "Lima", postalCode: "15000" };

type Options = {
  session: StoreSession | null;
  setSession: Dispatch<SetStateAction<StoreSession | null>>;
  cart: CartLine[];
  setCart: Dispatch<SetStateAction<CartLine[]>>;
  paymentsEnabled: boolean;
  setCartOpen: Dispatch<SetStateAction<boolean>>;
  openAuth: () => void;
};

export function useStoreCheckout({ session, setSession, cart, setCart, paymentsEnabled, setCartOpen, openAuth }: Options) {
  const [checkoutOpen, setCheckoutOpen] = useState(false);
  const [checkoutForm, setCheckoutForm] = useState<CheckoutForm>(emptyCheckoutForm);
  const [checkoutError, setCheckoutError] = useState("");
  const [checkoutSubmitting, setCheckoutSubmitting] = useState(false);
  const [checkoutResult, setCheckoutResult] = useState<CheckoutResult | null>(null);
  useEffect(() => {
    const query = new URLSearchParams(window.location.search);
    const payment = query.get("payment");
    const sessionId = query.get("session_id");
    if (payment === "cancelled") {
      setCheckoutError("El pago fue cancelado. Tu carrito permanece intacto.");
      setCheckoutOpen(true);
      window.history.replaceState({}, "", window.location.pathname);
      return;
    }
    if (payment !== "success" || !sessionId || !session) return;

    setCheckoutOpen(true);
    setCheckoutSubmitting(true);
    let attempts = 0;
    let cancelled = false;
    let timer: number | undefined;
    const checkPayment = async () => {
      try {
        const response = await fetch(`${API_URL}/api/store/checkout/${encodeURIComponent(sessionId)}`, {
          headers: { Authorization: `Bearer ${session.token}` },
        });
        if (cancelled) return;
        if (!response.ok) throw new Error("No se pudo verificar el pago.");
        const result = await response.json() as PaymentStatus;
        if (cancelled) return;
        if (result.status === "paid" && result.id && result.total != null) {
          setCheckoutResult({ id: result.id, total: result.total });
          setCart([]);
          setCheckoutSubmitting(false);
          window.history.replaceState({}, "", window.location.pathname);
          return;
        }
        if (++attempts < 10) timer = window.setTimeout(checkPayment, 1500);
        else throw new Error("El pago está confirmado y la venta sigue procesándose. Revisa nuevamente en unos minutos.");
      } catch (error) {
        if (cancelled) return;
        setCheckoutError(error instanceof Error ? error.message : "No se pudo verificar el pago.");
        setCheckoutSubmitting(false);
      }
    };
    void checkPayment();
    return () => { cancelled = true; window.clearTimeout(timer); };
  }, [session, setCart]);

  const checkout = () => {
    if (!paymentsEnabled) return;
    if (!session) {
      setCartOpen(false);
      openAuth();
      return;
    }

    setCheckoutForm(emptyCheckoutForm);
    setCheckoutError("");
    setCheckoutSubmitting(false);
    setCheckoutResult(null);
    setCartOpen(false);
    setCheckoutOpen(true);
  };

  const submitCheckout = async (event: FormEvent) => {
    event.preventDefault();
    if (!session) {
      setCheckoutOpen(false);
      openAuth();
      return;
    }

    const expectedLength = checkoutForm.invoiceType === 1 ? 11 : 8;
    if (!/^\d+$/.test(checkoutForm.customerDocumentNumber) || checkoutForm.customerDocumentNumber.length !== expectedLength) {
      setCheckoutError(checkoutForm.invoiceType === 1 ? "Ingresa un RUC válido de 11 dígitos." : "Ingresa un DNI válido de 8 dígitos.");
      return;
    }

    setCheckoutSubmitting(true);
    setCheckoutError("");
    try {
      const response = await fetch(`${API_URL}/api/store/checkout`, {
        method: "POST",
        headers: { "Content-Type": "application/json", Authorization: `Bearer ${session.token}` },
        body: JSON.stringify({
          invoiceType: checkoutForm.invoiceType,
          customerDocumentNumber: checkoutForm.customerDocumentNumber,
          phoneNumber: checkoutForm.phoneNumber,
          street: checkoutForm.street,
          city: checkoutForm.city,
          state: checkoutForm.state,
          postalCode: checkoutForm.postalCode,
          items: cart.map(line => ({ itemStockId: line.itemStockId, quantity: line.quantity })),
        }),
      });

      if (response.status === 401) {
        localStorage.removeItem("dls-store-session");
        setSession(null);
        setCheckoutSubmitting(false);
        setCheckoutOpen(false);
        openAuth();
        return;
      }
      if (!response.ok) {
        const problem = await response.json().catch(() => null) as { detail?: string; title?: string } | null;
        throw new Error(problem?.detail ?? problem?.title ?? "No se pudo registrar la venta.");
      }

      const result = await response.json() as IzipaySession | RegisteredSale;
      if ("status" in result && result.status === "registered") {
        setCheckoutResult({ id: result.id, total: result.total, paymentCollected: false });
        setCart([]);
        setCheckoutSubmitting(false);
        return;
      }
      if (!("sdkUrl" in result)) throw new Error("Respuesta de compra no válida.");
      await loadPaymentScript(result.sdkUrl);
      const transactionId = String(result.config.transactionId);
      const confirmPayment = async (paymentResult: IzipayResult) => {
        if (paymentResult.code !== "00") {
          setCheckoutError(paymentResult.messageUser ?? "El pago no fue aprobado.");
          setCheckoutSubmitting(false);
          return;
        }

        const confirmation = await fetch(`${API_URL}/api/store/payments/izipay/notification`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(paymentResult),
        });
        if (!confirmation.ok) throw new Error("El pago fue recibido, pero no se pudo confirmar la venta.");

        for (let attempt = 0; attempt < 10; attempt++) {
          const statusResponse = await fetch(`${API_URL}/api/store/checkout/${encodeURIComponent(transactionId)}`, {
            headers: { Authorization: `Bearer ${session.token}` },
          });
          const status = await statusResponse.json() as PaymentStatus;
          if (status.status === "paid" && status.id && status.total != null) {
            setCheckoutResult({ id: status.id, total: status.total });
            setCart([]);
            setCheckoutSubmitting(false);
            return;
          }
          await new Promise(resolve => window.setTimeout(resolve, 1000));
        }
        throw new Error("El pago está confirmado y la venta sigue procesándose.");
      };

      const izipayCheckout = new Izipay({ config: result.config });
      izipayCheckout.LoadForm({
        authorization: result.authorization,
        keyRSA: result.publicKey,
        callbackResponse: paymentResult => void confirmPayment(paymentResult).catch(error => {
          setCheckoutError(error instanceof Error ? error.message : "No se pudo confirmar el pago.");
          setCheckoutSubmitting(false);
        }),
      });
    } catch (error) {
      setCheckoutError(error instanceof Error ? error.message : "No se pudo registrar la venta.");
      setCheckoutSubmitting(false);
    }
  };
  return { checkoutOpen, setCheckoutOpen, checkoutForm, setCheckoutForm, checkoutError,
    checkoutSubmitting, checkoutResult, checkout, submitCheckout };
}
