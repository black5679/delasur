import httpClient from "../httpClient";
import type { Purchase, PurchaseDetail, PurchaseInput, PurchaseStatus } from "@/types/purchasing";
import type { PagedResponse, PageQuery } from "@/types/pagination";

const urlBase = "purchasing";

export const purchasingApi = {
  get: (params: PageQuery) => httpClient.get<PagedResponse<Purchase>>(`/${urlBase}`, { params }),
  getStatuses: () => httpClient.get<PurchaseStatus[]>(`/${urlBase}/statuses`),
  getById: (purchaseId: number) => httpClient.get<PurchaseDetail>(`/${urlBase}/${purchaseId}`),
  create: (data: PurchaseInput) => httpClient.post<void>(`/${urlBase}`, data),
  update: (purchaseId: number, data: PurchaseInput) =>
    httpClient.put<void>(`/${urlBase}/${purchaseId}`, { purchaseId, ...data }),
  confirm: (purchaseId: number) => httpClient.post<void>(`/${urlBase}/${purchaseId}/confirm`),
  delete: (purchaseId: number) => httpClient.delete<void>(`/${urlBase}/${purchaseId}`),
};
