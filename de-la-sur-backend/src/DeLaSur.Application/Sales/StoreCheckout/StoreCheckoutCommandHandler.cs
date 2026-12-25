using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Sales.Register;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Sales.StoreCheckout;

internal sealed class StoreCheckoutCommandHandler(
    IApplicationDbContext context,
    IUserContext userContext,
    ICommandHandler<RegisterSaleCommand, RegisterSaleResponse> registerSaleHandler)
    : ICommandHandler<StoreCheckoutCommand, RegisterSaleResponse>
{
    public async Task<Result<RegisterSaleResponse>> Handle(StoreCheckoutCommand command, CancellationToken cancellationToken)
    {
        if (!userContext.IsAuthenticated)
        {
            return Result.Failure<RegisterSaleResponse>(SaleErrors.InvalidRequest());
        }

        User? customer = await context.Users.AsNoTracking().SingleOrDefaultAsync(
            user => user.Id == userContext.UserId && user.Roles.Any(role => role.Role == UserRole.Customer) && user.IsActive,
            cancellationToken);
        if (customer is null)
        {
            return Result.Failure<RegisterSaleResponse>(SaleErrors.InvalidRequest());
        }

        string series = command.InvoiceType == ElectronicInvoiceType.Invoice ? "F001" : "B001";
        var saleCommand = new RegisterSaleCommand(
            command.InvoiceType,
            series,
            0,
            command.CustomerDocumentNumber.Trim(),
            $"{customer.FirstName} {customer.LastName}",
            command.Items.Select(item => new RegisterSaleItemCommand(item.ItemStockId, item.Quantity)).ToList());
        return await registerSaleHandler.Handle(saleCommand, cancellationToken);
    }
}