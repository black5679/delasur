import httpClient from "../httpClient";
import type { ProductType, SlotType, SlotTypeInput } from "@/types/slot-type";

export const slotTypesApi = {
  get: () => httpClient.get<SlotType[]>("/slottypes"),
  getProductTypes: () => httpClient.get<ProductType[]>("/slottypes/product-types"),
  create: (data: Omit<SlotTypeInput, "isActive">) => httpClient.post<{ id: number }>("/slottypes", data),
  update: (id: number, data: SlotTypeInput) => httpClient.put<void>(`/slottypes/${id}`, { id, ...data }),
  delete: (id: number) => httpClient.delete<void>(`/slottypes/${id}`),
};
