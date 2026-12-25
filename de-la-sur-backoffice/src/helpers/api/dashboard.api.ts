import httpClient from "../httpClient";
import type { DashboardData } from "@/types/dashboard";

export const dashboardApi = {
  get: () => httpClient.get<DashboardData>("/dashboard"),
};
