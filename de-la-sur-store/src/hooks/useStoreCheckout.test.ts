import { act, renderHook } from "@testing-library/react";
import type { FormEvent } from "react";
import { afterEach, expect, it, vi } from "vitest";
import { useStoreCheckout } from "./useStoreCheckout";
import { loadPaymentScript } from "../utils/store";

vi.mock("../utils/store", async importOriginal => ({
  ...await importOriginal<typeof import("../utils/store")>(), loadPaymentScript: vi.fn(),
}));
afterEach(() => vi.unstubAllGlobals());

it("registers the sale and clears the cart without loading the payment SDK", async () => {
  const setCart = vi.fn();
  const fetchMock = vi.fn().mockResolvedValue({ ok: true, status: 200,
    json: async () => ({ status: "registered", id: 42, total: 236 }) });
  vi.stubGlobal("fetch", fetchMock);
  const { result } = renderHook(() => useStoreCheckout({
    session: { token: "token", name: "Cliente", email: "customer@example.test" },
    setSession: vi.fn(), cart: [], setCart, paymentsEnabled: true, setCartOpen: vi.fn(), openAuth: vi.fn(),
  }));
  act(() => result.current.setCheckoutForm({ invoiceType: 2, customerDocumentNumber: "76543210",
    phoneNumber: "999999999", street: "Av. Principal 123", city: "Lima", state: "Lima", postalCode: "15000" }));
  await act(() => result.current.submitCheckout({ preventDefault: vi.fn() } as unknown as FormEvent));
  expect(result.current.checkoutResult).toEqual({ id: 42, total: 236, paymentCollected: false });
  expect(result.current.checkoutSubmitting).toBe(false);
  expect(setCart).toHaveBeenCalledWith([]);
  expect(loadPaymentScript).not.toHaveBeenCalled();
  expect(fetchMock).toHaveBeenCalledTimes(1);
});
