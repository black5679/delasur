using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Pricing;
using DeLaSur.Domain.Sales;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeLaSur.Application.Sales.Register;

internal sealed class RegisterSaleCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RegisterSaleCommand, RegisterSaleResponse>
{
    public async Task<Result<RegisterSaleResponse>> Handle(
        RegisterSaleCommand command,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(command.PaymentReference))
        {
            Sale? existing = await context.Sales.AsNoTracking()
                .SingleOrDefaultAsync(sale => sale.PaymentReference == command.PaymentReference, cancellationToken);
            if (existing is not null)
            {
                ElectronicInvoice invoice = await context.ElectronicInvoices.AsNoTracking()
                    .SingleAsync(value => value.SaleId == existing.Id, cancellationToken);
                return new RegisterSaleResponse(existing.Id, existing.Subtotal, existing.TaxTotal, existing.Total, invoice.Id, invoice.Status);
            }
        }

        int[] stockIds = command.Items.Select(item => item.ItemStockId).ToArray();
        List<ItemStock> stocks = await context.ItemStocks
            .Where(stock => stockIds.Contains(stock.Id))
            .ToListAsync(cancellationToken);

        if (stocks.Count != stockIds.Length)
        {
            return Result.Failure<RegisterSaleResponse>(SaleErrors.InvalidRequest());
        }

        Dictionary<int, decimal> configuredPrices = await context.ItemStockPrices
            .Where(price => stockIds.Contains(price.ItemStockId))
            .ToDictionaryAsync(price => price.ItemStockId, price => price.Amount, cancellationToken);

        foreach (RegisterSaleItemCommand item in command.Items)
        {
            ItemStock stock = stocks.Single(stock => stock.Id == item.ItemStockId);
            if (stock.Stock < item.Quantity)
            {
                return Result.Failure<RegisterSaleResponse>(SaleErrors.InsufficientStock(item.ItemStockId));
            }

            if (!item.UnitPrice.HasValue && !configuredPrices.ContainsKey(item.ItemStockId))
            {
                return Result.Failure<RegisterSaleResponse>(PricingErrors.PriceNotConfigured(item.ItemStockId));
            }
        }

        var sale = new Sale(dateTimeProvider.UtcNow, command.CustomerDocumentNumber, command.CustomerName, command.PaymentReference);
        await using IDbContextTransaction transaction = await context.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (RegisterSaleItemCommand item in command.Items)
            {
                ItemStock stock = stocks.Single(stock => stock.Id == item.ItemStockId);
                decimal unitPrice = item.UnitPrice ?? configuredPrices[item.ItemStockId];
                stock.Update(-item.Quantity);
                sale.AddItem(stock.Id, stock.ItemId, stock.Name, item.Quantity, unitPrice);
            }

            await context.Sales.AddAsync(sale, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            int invoiceNumber = command.Number;
            if (invoiceNumber == 0)
            {
                await context.AcquireInvoiceSeriesLockAsync(command.Series, cancellationToken);
                invoiceNumber = (await context.ElectronicInvoices
                    .Where(invoice => invoice.Series == command.Series)
                    .MaxAsync(invoice => (int?)invoice.Number, cancellationToken) ?? 0) + 1;
            }

            var invoice = new ElectronicInvoice(
                command.InvoiceType,
                command.Series,
                invoiceNumber,
                sale.CustomerDocumentNumber,
                sale.CustomerName,
                sale.Total,
                sale.TaxTotal,
                ElectronicInvoiceStatusCode.Pending,
                "Queued for electronic issuance.",
                null,
                sale.Id);

            await context.ElectronicInvoices.AddAsync(invoice, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new RegisterSaleResponse(
                sale.Id,
                sale.Subtotal,
                sale.TaxTotal,
                sale.Total,
                invoice.Id,
                invoice.Status);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
