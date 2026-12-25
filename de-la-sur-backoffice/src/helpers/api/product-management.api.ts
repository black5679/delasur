import httpClient from "../httpClient";
import type { ManagedProduct, ManagedProductInput, RecipeMaterial } from "@/types/product-management";
export const productManagementApi = {
  get: () => httpClient.get<ManagedProduct[]>("/products"),
  getById: (id: number) => httpClient.get<ManagedProduct>(`/products/${id}`),
  getMaterials: () => httpClient.get<RecipeMaterial[]>("/products/materials"),
  createWithImages: (product: Omit<ManagedProductInput, "isActive">, images: File[]) => {
    const data = new FormData();
    data.append("product", JSON.stringify(product));
    images.forEach(image => data.append("images", image));
    return httpClient.post<{ id: number }>("/products", data,
      { headers: { "Content-Type": "multipart/form-data" } });
  },
  updateWithImages: (id: number, product: ManagedProductInput, images: File[], deletedImageIds: number[]) => {
    const data = new FormData();
    data.append("product", JSON.stringify({ id, ...product }));
    data.append("deletedImageIds", JSON.stringify(deletedImageIds));
    images.forEach(image => data.append("images", image));
    return httpClient.put<void>(`/products/${id}`, data,
      { headers: { "Content-Type": "multipart/form-data" } });
  },
  delete: (id: number) => httpClient.delete<void>(`/products/${id}`),
  uploadImage: (id: number, file: File, isPrimary: boolean) => {
    const data = new FormData();
    data.append("file", file);
    data.append("isPrimary", String(isPrimary));
    return httpClient.post<{ id: number }>(`/products/${id}/images`, data,
      { headers: { "Content-Type": "multipart/form-data" } });
  },
  deleteImage: (productId: number, imageId: number) =>
    httpClient.delete<void>(`/products/${productId}/images/${imageId}`),
};
