export type PendingPurchaseItem = {
  purchaseItemId: number;
  length: number;
  width: number;
  height: number;
  carat: number;
  measurementUnitSymbol: string;
  itemId: number;
  name: string;
  purchasedQuantity: number;
  receivedQuantity: number;
  pendingQuantity: number;
  price: number;
};

export type PendingPurchase = {
  id: number;
  supplierName: string;
  purchaseDate: string;
  documentNumber: string;
  currency: string;
  items: PendingPurchaseItem[];
};

export type GoodsReceiptInput = {
  purchaseId: number;
  items: { purchaseItemId: number; itemId: number; vaultId: number; quantity: number; price: number }[];
};