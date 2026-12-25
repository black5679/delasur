import httpClient from "../httpClient";
import type { Complaint } from "@/types/complaint";
import type { PagedResponse, PageQuery } from "@/types/pagination";
export const complaintsApi = { get: (params: PageQuery) => httpClient.get<PagedResponse<Complaint>>("/complaints", { params }), respond: (id: number, response: string) => httpClient.put(`/complaints/${id}/response`, { response }) };
