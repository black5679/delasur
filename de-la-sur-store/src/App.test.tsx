import { cleanup, fireEvent, render, screen } from "@testing-library/react";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import App from "./App";

beforeEach(() => {
  localStorage.clear();
  window.history.replaceState({}, "", "/");
  vi.stubGlobal("fetch", vi.fn(async (url: string) => ({
    ok: true,
    json: async () => url.endsWith("payments/status") ? { enabled: false } : url.endsWith("/gems")
      ? [{ itemStockId: 2, name: "Amatista", price: 50, currency: "PEN", availableQuantity: 2, carat: 1 }]
      : [{ itemStockId: 1, name: "Anillo oro", price: 100, currency: "PEN", availableQuantity: 2, carat: 0 }],
  })));
});

afterEach(() => {
  cleanup();
  vi.unstubAllGlobals();
});

describe("store composition", () => {
  it("switches catalogs and resets the jewelry category", async () => {
    render(<App />);
    await screen.findByText("Anillo oro");
    fireEvent.click(screen.getByRole("button", { name: "Anillos" }));
    fireEvent.click(screen.getByRole("button", { name: "Gemas sueltas" }));
    expect(screen.getByText("Amatista")).toBeInTheDocument();
    expect(screen.queryByText("Anillo oro")).not.toBeInTheDocument();
  });

  it("adds an item through Storefront and renders a single cart", async () => {
    render(<App />);
    await screen.findByText("Anillo oro");
    fireEvent.click(screen.getByRole("button", { name: "Agregar a la bolsa" }));
    expect(document.querySelectorAll(".cart-drawer")).toHaveLength(1);
    expect(document.querySelector(".cart-drawer")).toHaveClass("open");
    expect(JSON.parse(localStorage.getItem("dls-cart")!)[0].quantity).toBe(1);
  });
});
