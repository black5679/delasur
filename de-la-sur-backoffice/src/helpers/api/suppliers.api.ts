import httpClient from "../httpClient";
import type { Supplier, SupplierInput } from "@/types/supplier";
export const suppliersApi = {
  get: () => httpClient.get<Supplier[]>("/suppliers"),
  getById: (id: number) => httpClient.get<Supplier>(`/suppliers/${id}`),
  create: (data: Omit<SupplierInput, "isActive">) => httpClient.post("/suppliers", data),
  update: (id: number, data: SupplierInput) => httpClient.put(`/suppliers/${id}`, { id, ...data }),
  delete: (id: number) => httpClient.delete(`/suppliers/${id}`),
};
