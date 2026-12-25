import { afterEach, describe, expect, it, vi } from "vitest";
import { categoryOf, loadCatalog, money, productIdFromPath, readCart } from "./store";

afterEach(() => {
  vi.unstubAllGlobals();
  localStorage.clear();
  window.history.replaceState({}, "", "/");
});

describe("store utilities", () => {
  it.each([
    ["Anillo Solitario", "Anillos"],
    ["Pendientes de oro", "Aretes"],
    ["Cadena con dije", "Collares"],
    ["Brazalete clásico", "Pulseras"],
    ["Broche", "Otros"],
  ] as const)("classifies %s as %s", (name, expected) => {
    expect(categoryOf(name)).toBe(expected);
  });

  it("formats prices and handles products without a price", () => {
    expect(money(1234.5)).toContain("1,234.50");
    expect(money(null)).toBe("Precio a consultar");
  });

  it("reads product identifiers and survives corrupt local cart data", () => {
    window.history.replaceState({}, "", "/producto/42");
    expect(productIdFromPath()).toBe(42);
    localStorage.setItem("dls-cart", "invalid-json");
    expect(readCart()).toEqual([]);
  });

  it("loads and tags catalog results", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(new Response(JSON.stringify([{
      itemStockId: 7,
      itemId: 3,
      name: "Anillo",
      description: null,
      availableQuantity: 2,
      vaultId: 1,
      vaultName: "Tienda",
      length: 0,
      width: 0,
      height: 0,
      carat: 0,
      price: 120,
      currency: "PEN",
      imagePath: null,
    }]), { status: 200 })));

    const result = await loadCatalog("/api/store/catalog", "product");

    expect(fetch).toHaveBeenCalledWith("http://localhost:5000/api/store/catalog");
    expect(result[0]).toMatchObject({ itemStockId: 7, catalogType: "product" });
  });

  it("rejects unsuccessful catalog responses", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValue(new Response(null, { status: 500 })));
    await expect(loadCatalog("/api/store/catalog", "product")).rejects.toThrow("Catalog request failed");
  });
});
