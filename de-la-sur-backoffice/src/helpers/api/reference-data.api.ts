import httpClient from "../httpClient";
import type { ReferenceData } from "@/types/reference-data";
export const referenceDataApi = { get: () => httpClient.get<ReferenceData>("/referenceData") };
