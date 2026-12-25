using System.Security.Cryptography;
using System.Text.Json;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Payments;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Pricing;
using DeLaSur.Domain.Sales;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Store;

public sealed record CreateCheckoutCommand(int InvoiceType, string CustomerDocumentNumber, string PhoneNumber,
    string Street, string City, string State, string PostalCode, List<CheckoutItem> Items) : ICommand<PaymentSession>;
public sealed record CheckoutItem(int ItemStockId, int Quantity);

internal sealed class CreateCheckoutCommandHandler(IApplicationDbContext context, IUserContext userContext,
    IStorePaymentGateway gateway) : ICommandHandler<CreateCheckoutCommand, PaymentSession>
{
    public async Task<Result<PaymentSession>> Handle(CreateCheckoutCommand request, CancellationToken cancellationToken)
    {
        if (!gateway.Enabled)
        {
            return Result.Failure<PaymentSession>(Error.Failure("Store.PaymentsDisabled", "Los pagos con tarjeta están temporalmente deshabilitados."));
        }
        if (!IsValidRequest(request))
        {
            return Result.Failure<PaymentSession>(Error.Problem("Store.InvalidCheckout", "Los datos de la compra no son válidos."));
        }
        if (!gateway.IsConfigured)
        {
            return Result.Failure<PaymentSession>(Error.Failure("Store.PaymentNotConfigured", "La pasarela Izipay no está configurada."));
        }
        User? customer = await context.Users.AsNoTracking().SingleOrDefaultAsync(
            user => user.Id == userContext.UserId && user.IsActive && user.Roles.Any(role => role.Role == UserRole.Customer), cancellationToken);
        if (customer is null)
        {
            return Result.Failure<PaymentSession>(Error.Problem("Store.Unauthorized", "Cliente no autorizado."));
        }

        int[] stockIds = request.Items.Select(item => item.ItemStockId).ToArray();
        List<ItemStock> stocks = await context.ItemStocks.AsNoTracking().Where(stock => stockIds.Contains(stock.Id)).ToListAsync(cancellationToken);
        List<ItemStockPrice> prices = await context.ItemStockPrices.AsNoTracking().Where(price => stockIds.Contains(price.ItemStockId)).ToListAsync(cancellationToken);
        if (stocks.Count != stockIds.Length || prices.Count != stockIds.Length ||
            request.Items.Any(item => stocks.Single(stock => stock.Id == item.ItemStockId).Stock < item.Quantity) ||
            prices.Select(price => price.Currency.ToUpperInvariant()).Distinct().Count() != 1)
        {
            return Result.Failure<PaymentSession>(Error.Conflict("Store.CartChanged", "El precio o la disponibilidad del carrito cambió. Actualiza la tienda e inténtalo nuevamente."));
        }

        decimal amount = request.Items.Sum(item => prices.Single(price => price.ItemStockId == item.ItemStockId).Amount * item.Quantity);
        string currency = prices[0].Currency.ToUpperInvariant();
        string transactionId = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{RandomNumberGenerator.GetInt32(10, 99)}";
        string itemsJson = JsonSerializer.Serialize(request.Items);
        var attempt = new SalePaymentAttempt(transactionId, customer.Id, request.InvoiceType,
            request.CustomerDocumentNumber.Trim(), $"{customer.FirstName} {customer.LastName}", itemsJson, amount, currency);
        await context.SalePaymentAttempts.AddAsync(attempt, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return await gateway.CreateSessionAsync(new(transactionId, amount, currency, customer.Id,
            customer.FirstName, customer.LastName, customer.Email, new(request.InvoiceType, request.CustomerDocumentNumber,
                request.PhoneNumber, request.Street, request.City, request.State, request.PostalCode)), cancellationToken);
    }

    internal static bool IsValidRequest(CreateCheckoutCommand request) =>
        request.Items is not null && request.Items.Count is > 0 and <= 40 && request.Items.All(item => item.ItemStockId > 0 && item.Quantity > 0) &&
        request.Items.Select(item => item.ItemStockId).Distinct().Count() == request.Items.Count && request.InvoiceType is 1 or 2 &&
        !string.IsNullOrEmpty(request.CustomerDocumentNumber) && request.CustomerDocumentNumber.All(char.IsDigit) && request.CustomerDocumentNumber.Length == (request.InvoiceType == 1 ? 11 : 8) &&
        !string.IsNullOrEmpty(request.PhoneNumber) && request.PhoneNumber.All(char.IsDigit) && request.PhoneNumber.Length is >= 9 and <= 15 &&
        !string.IsNullOrWhiteSpace(request.Street) && request.Street.Length <= 100 &&
        !string.IsNullOrWhiteSpace(request.City) && request.City.Length <= 50 &&
        !string.IsNullOrWhiteSpace(request.State) && request.State.Length <= 50 &&
        !string.IsNullOrEmpty(request.PostalCode) && request.PostalCode.All(char.IsDigit) && request.PostalCode.Length == 5;

}
