import type { GemInput, Gems, MetalInput, RawMaterial, RawMaterialCatalogs } from "@/types/raw-materials";
import httpClient from "../httpClient";

const urlBase = "rawmaterials";
export const rawMaterialsApi = {
  get: () => httpClient.get<RawMaterial[]>(`/${urlBase}`),
  getCatalogs: () => httpClient.get<RawMaterialCatalogs>(`/${urlBase}/catalogs`),
  getGems: () => httpClient.get<Gems[]>(`/${urlBase}/gems`),
  createGem: (data: GemInput) => httpClient.post<{ id: number }>(`/${urlBase}/register-gem`, data),
  createMetal: (data: MetalInput) => httpClient.post<{ id: number }>(`/${urlBase}/register-metal`, data),
};