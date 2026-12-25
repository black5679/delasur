export type PurchaseItem = { itemId: number; name: string; length: number; width: number; height: number; carat: number; quantity: number; price: number; subtotal: number; measurementUnitId: number };
export type Purchase = { id: number; supplierId: number; supplierName: string; purchaseDate: string; documentNumber: string; currency: string; status: string; total: number };
export type PurchaseDetail = Purchase & { documentType: string; exchangeRate: number; paymentTerm: string; dueDate: string | null; expectedDeliveryDate: string | null; notes: string | null; subtotal: number; discount: number; tax: number; otherCosts: number; items: PurchaseItem[] };
export type PurchaseItemRequest = Omit<PurchaseItem, "subtotal">;
export type PurchaseInput = { supplierId: number; purchaseDate: string; documentType: string; documentNumber: string; currency: string; exchangeRate: number; paymentTerm: string; dueDate: string | null; expectedDeliveryDate: string | null; status: string; notes: string | null; discount: number; tax: number; otherCosts: number; items: PurchaseItemRequest[] };

export type PurchaseStatus = { id: number; code: string; name: string; sortOrder: number };
