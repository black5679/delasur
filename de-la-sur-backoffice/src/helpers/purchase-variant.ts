import type { PurchaseItemRequest } from "@/types/purchasing";

type Variant = Pick<PurchaseItemRequest, "itemId" | "length" | "width" | "height" | "carat">;

export const purchaseVariantKey = (item: Variant): string =>
  JSON.stringify([item.itemId, item.length, item.width, item.height, item.carat]);

export function duplicatePurchaseVariants(items: Variant[]): Set<string> {
  const seen = new Set<string>();
  const duplicates = new Set<string>();
  for (const item of items) {
    if (item.itemId <= 0) continue;
    const key = purchaseVariantKey(item);
    if (seen.has(key)) duplicates.add(key);
    seen.add(key);
  }
  return duplicates;
}
