import { describe, expect, it } from "vitest";
import { duplicatePurchaseVariants } from "./purchase-variant";

const gem = { itemId: 1, length: 5, width: 4, height: 3, carat: 1 };

describe("purchase variants", () => {
  it.each(["length", "width", "height", "carat"] as const)("allows the same article with a different %s", field => {
    expect(duplicatePurchaseVariants([gem, { ...gem, [field]: gem[field] + 1 }]).size).toBe(0);
  });

  it("rejects the same article and variant even when commercial data differs", () => {
    const lines = [{ ...gem, quantity: 1, price: 10 }, { ...gem, quantity: 2, price: 20 }];
    expect(duplicatePurchaseVariants(lines).size).toBe(1);
  });

  it("does not conflate different articles or empty rows", () => {
    expect(duplicatePurchaseVariants([gem, { ...gem, itemId: 2 }, { ...gem, itemId: 0 }, { ...gem, itemId: 0 }]).size).toBe(0);
  });
});
