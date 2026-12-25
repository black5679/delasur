export type DashboardData = {
  metrics: {
    monthlyRevenue: number;
    monthlySales: number;
    pendingPurchases: number;
    pendingManufacturing: number;
    pendingComplaints: number;
    availableStock: number;
    activeVaults: number;
  };
  salesByMonth: { year: number; month: number; total: number }[];
  recentSales: { id: number; saleDate: string; customerName: string; total: number; itemCount: number }[];
  vaults: { id: number; name: string; availableQuantity: number }[];
};
