using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Dashboard;

internal sealed class GetDashboardQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetDashboardQuery, DashboardResponse>
{
    public async Task<Result<DashboardResponse>> Handle(GetDashboardQuery query, CancellationToken cancellationToken)
    {
        DateTime monthStart = new(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime chartStart = monthStart.AddMonths(-5);
        DateTime nextMonth = monthStart.AddMonths(1);

        decimal monthlyRevenue = await context.Sales.AsNoTracking()
            .Where(x => x.SaleDate >= monthStart && x.SaleDate < nextMonth)
            .SumAsync(x => x.Total, cancellationToken);
        int monthlySales = await context.Sales.AsNoTracking()
            .CountAsync(x => x.SaleDate >= monthStart && x.SaleDate < nextMonth, cancellationToken);
        int pendingPurchases = await context.Purchases.AsNoTracking().CountAsync(x => x.StatusId == 1, cancellationToken);
        int pendingManufacturing = await context.ManufacturingOrders.AsNoTracking().CountAsync(x => x.StatusId == 1, cancellationToken);
        int pendingComplaints = await context.Complaints.AsNoTracking().CountAsync(x => x.Status == "Pending", cancellationToken);

        var vaultRows = await context.Vaults.AsNoTracking().Where(x => x.IsActive)
            .Select(x => new { x.Id, x.Name, AvailableQuantity = x.ItemStocks.Sum(stock => stock.Stock) })
            .OrderByDescending(x => x.AvailableQuantity).Take(6).ToListAsync(cancellationToken);
        var vaults = vaultRows
            .Select(x => new DashboardVault(x.Id, x.Name, x.AvailableQuantity)).ToList();
        int availableStock = await context.ItemStocks.AsNoTracking()
            .Where(x => x.Vault!.IsActive).SumAsync(x => x.Stock, cancellationToken);

        List<DashboardMonthlySale> salesByMonth = await context.Sales.AsNoTracking()
            .Where(x => x.SaleDate >= chartStart && x.SaleDate < nextMonth)
            .GroupBy(x => new { x.SaleDate.Year, x.SaleDate.Month })
            .Select(group => new DashboardMonthlySale(group.Key.Year, group.Key.Month, group.Sum(x => x.Total)))
            .ToListAsync(cancellationToken);
        List<DashboardRecentSale> recentSales = await context.Sales.AsNoTracking()
            .OrderByDescending(x => x.SaleDate).ThenByDescending(x => x.Id).Take(5)
            .Select(x => new DashboardRecentSale(x.Id, x.SaleDate, x.CustomerName, x.Total, x.Items.Sum(item => item.Quantity)))
            .ToListAsync(cancellationToken);

        DashboardMetrics metrics = new(monthlyRevenue, monthlySales, pendingPurchases, pendingManufacturing,
            pendingComplaints, availableStock, await context.Vaults.AsNoTracking().CountAsync(x => x.IsActive, cancellationToken));
        return new DashboardResponse(metrics, salesByMonth, recentSales, vaults);
    }
}
