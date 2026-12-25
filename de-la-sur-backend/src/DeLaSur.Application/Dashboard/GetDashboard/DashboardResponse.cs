using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Dashboard;

public sealed record DashboardResponse(DashboardMetrics Metrics, IReadOnlyList<DashboardMonthlySale> SalesByMonth,
    IReadOnlyList<DashboardRecentSale> RecentSales, IReadOnlyList<DashboardVault> Vaults);
