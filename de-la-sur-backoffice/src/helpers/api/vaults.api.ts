import httpClient from "../httpClient";
import type { Vault, VaultInput, VaultType } from "@/types/vault";

export const vaultsApi = {
  get: () => httpClient.get<Vault[]>("/vaults"),
  getById: (id: number) => httpClient.get<Vault>(`/vaults/${id}`),
  getTypes: () => httpClient.get<VaultType[]>("/vaults/types"),
  create: (data: Omit<VaultInput, "isActive">) => httpClient.post<{ id: number }>("/vaults", data),
  update: (id: number, data: VaultInput) => httpClient.put<void>(`/vaults/${id}`, { id, ...data }),
  delete: (id: number) => httpClient.delete<void>(`/vaults/${id}`),
};
