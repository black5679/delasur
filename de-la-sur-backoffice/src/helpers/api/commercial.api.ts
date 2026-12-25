import httpClient from "../httpClient";
import type { ElectronicInvoice, ElectronicInvoiceInput, PricingItem, Sale, SaleInput } from "@/types/commercial";
import type { PagedResponse, PageQuery } from "@/types/pagination";

export const pricingApi = {
  get: () => httpClient.get<PricingItem[]>("/pricing/item-stocks"),
  set: (itemStockId: number, amount: number, currency: string) =>
    httpClient.put("/pricing/item-stocks", { itemStockId, amount, currency }),
};

export const salesApi = {
  get: (params: PageQuery) => httpClient.get<PagedResponse<Sale>>("/sales", { params }),
  getSummary: () => httpClient.get<{ todayCount: number; todayTotal: number; pendingInvoices: number }>("/sales/summary"),
  create: (data: SaleInput) => httpClient.post("/sales", data),
};

export const billingApi = {
  get: (params: PageQuery) => httpClient.get<PagedResponse<ElectronicInvoice>>("/billing/invoices", { params }),
  issue: (data: ElectronicInvoiceInput) => httpClient.post("/billing/invoices", data),
};
