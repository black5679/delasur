import httpClient from "../httpClient";
import type { GoodsReceiptInput, PendingPurchase } from "@/types/receiving";

export const receivingApi = {
  getPendingPurchases: () => httpClient.get<PendingPurchase[]>("/receiving/pending-purchases"),
  register: (data: GoodsReceiptInput) => httpClient.post<void>("/receiving", data),
};