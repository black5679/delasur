import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import type { CartLine } from "../types/store";
import CartDrawer from "./CartDrawer";

const line: CartLine = {
  itemStockId: 10,
  itemId: 4,
  name: "Anillo Aurora",
  description: null,
  availableQuantity: 3,
  vaultId: 1,
  vaultName: "Tienda",
  length: 0,
  width: 0,
  height: 0,
  carat: 1,
  price: 320,
  currency: "PEN",
  catalogType: "product",
  imagePath: null,
  quantity: 2,
};

describe("CartDrawer", () => {
  it("shows an empty state and closes from the overlay", () => {
    const onClose = vi.fn();
    const { container } = render(<CartDrawer open cart={[]} totalUnits={0} total={0}
      paymentsEnabled onClose={onClose} onChangeQuantity={vi.fn()} onCheckout={vi.fn()} />);

    expect(screen.getByText(/bolsa está vacía/i)).toBeInTheDocument();
    fireEvent.click(container.querySelector(".cart-overlay")!);
    expect(onClose).toHaveBeenCalledOnce();
  });

  it("changes quantities and starts checkout when payments are enabled", () => {
    const onChangeQuantity = vi.fn();
    const onCheckout = vi.fn();
    render(<CartDrawer open cart={[line]} totalUnits={2} total={640}
      paymentsEnabled onClose={vi.fn()} onChangeQuantity={onChangeQuantity} onCheckout={onCheckout} />);

    fireEvent.click(screen.getByRole("button", { name: "+" }));
    fireEvent.click(screen.getByRole("button", { name: /continuar con la compra/i }));
    expect(onChangeQuantity).toHaveBeenCalledWith(10, 1);
    expect(onCheckout).toHaveBeenCalledOnce();
  });

  it("blocks checkout when the payment provider is unavailable", () => {
    render(<CartDrawer open cart={[line]} totalUnits={2} total={640}
      paymentsEnabled={false} onClose={vi.fn()} onChangeQuantity={vi.fn()} onCheckout={vi.fn()} />);

    expect(screen.getByRole("button", { name: /pagos temporalmente no disponibles/i })).toBeDisabled();
  });
});
