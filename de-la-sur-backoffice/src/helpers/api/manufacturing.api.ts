import httpClient from "../httpClient";
import type { ManufacturingInput, ManufacturingOrder, RawMaterialStock } from "@/types/manufacturing";
import type { PagedResponse, PageQuery } from "@/types/pagination";
export const manufacturingApi = {
  get: (params: PageQuery) => httpClient.get<PagedResponse<ManufacturingOrder>>("/manufacturing", { params }),
  getById: (id: number) => httpClient.get<ManufacturingOrder>(`/manufacturing/${id}`),
  getMaterials: () => httpClient.get<RawMaterialStock[]>("/manufacturing/materials"),
  create: (data: ManufacturingInput) => httpClient.post<{ id: number }>("/manufacturing", data),
  update: (id: number, data: ManufacturingInput) => httpClient.put<void>(`/manufacturing/${id}`, { id, ...data }),
  confirm: (id: number) => httpClient.post<void>(`/manufacturing/${id}/confirm`),
  delete: (id: number) => httpClient.delete<void>(`/manufacturing/${id}`),
};
