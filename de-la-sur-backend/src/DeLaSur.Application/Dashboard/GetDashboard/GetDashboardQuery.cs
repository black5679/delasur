using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Dashboard;

public sealed record GetDashboardQuery : IQuery<DashboardResponse>;
public sealed record DashboardMetrics(decimal MonthlyRevenue, int MonthlySales, int PendingPurchases,
    int PendingManufacturing, int PendingComplaints, int AvailableStock, int ActiveVaults);
public sealed record DashboardMonthlySale(int Year, int Month, decimal Total);
public sealed record DashboardRecentSale(int Id, DateTime SaleDate, string CustomerName, decimal Total, int ItemCount);
public sealed record DashboardVault(int Id, string Name, int AvailableQuantity);

