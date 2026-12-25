using DeLaSur.Application.Complaints;
using DeLaSur.Application.Manufacturing.Common;
using DeLaSur.Application.Manufacturing.Create;
using DeLaSur.Application.Pricing.Set;
using DeLaSur.Application.Purchasing.Register;
using DeLaSur.Application.Purchasing.Update;
using DeLaSur.Application.Receiving.Register;
using DeLaSur.Application.Sales.StoreCheckout;
using DeLaSur.Application.Users.Manage;
using DeLaSur.Domain.Billing;
using FluentValidation.Results;
using Xunit;

namespace DeLaSur.Application.Tests;

public sealed class CommandValidatorTests
{
    [Theory]
    [InlineData(2, 1, 1, 1)]
    [InlineData(1, 2, 1, 1)]
    [InlineData(1, 1, 2, 1)]
    [InlineData(1, 1, 1, 2)]
    public void Purchase_accepts_same_article_with_different_variant(decimal length, decimal width, decimal height, decimal carat)
    {
        var first = new RegisterPurchaseItemCommand(1, "Gem", 1, 1, 1, 1, 2, 10);
        RegisterPurchaseItemCommand second = first with { Length = length, Width = width, Height = height, Carat = carat };
        var command = new RegisterPurchaseCommand(1, UtcDate(), "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0, [first, second]);

        Assert.True(new RegisterPurchaseCommandValidator().Validate(command).IsValid);
        var update = new UpdatePurchaseCommand(1, 1, UtcDate(), "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0,
            [new(1, "Gem", 1, 1, 1, 1, 2, 10), new(1, "Gem", length, height, width, carat, 2, 10)]);
        Assert.True(new UpdatePurchaseCommandValidator().Validate(update).IsValid);
    }

    [Fact]
    public void Identical_variants_are_rejected_even_when_price_or_quantity_differ()
    {
        var first = new RegisterPurchaseItemCommand(1, "Gem", 1, 2, 3, 1, 2, 10);
        var command = new RegisterPurchaseCommand(1, UtcDate(), "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0, [first, first with { Quantity = 3, Price = 20 }]);
        Assert.Contains(new RegisterPurchaseCommandValidator().Validate(command).Errors, error => error.PropertyName == "Items");
        var update = new UpdatePurchaseCommand(1, 1, UtcDate(), "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0,
            [new(1, "Gem", 1, 2, 3, 1, 2, 10), new(1, "Gem", 1, 2, 3, 1, 3, 20)]);
        Assert.Contains(new UpdatePurchaseCommandValidator().Validate(update).Errors, error => error.PropertyName == "Items");
    }

    [Fact]
    public void Dimensions_that_would_lose_precision_in_stock_are_rejected()
    {
        var command = new RegisterPurchaseCommand(1, UtcDate(), "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0, [new(1, "Gem", 1.001m, 1, 1, 1, 2, 10)]);
        Assert.Contains(new RegisterPurchaseCommandValidator().Validate(command).Errors, error => error.PropertyName == "Items[0].Length");
    }
    [Theory]
    [InlineData(ElectronicInvoiceType.Receipt, "1234567")]
    [InlineData(ElectronicInvoiceType.Receipt, "1234567A")]
    [InlineData(ElectronicInvoiceType.Invoice, "2012345678")]
    [InlineData(ElectronicInvoiceType.Invoice, "201234567890")]
    public void Checkout_rejects_invalid_document_formats(
        ElectronicInvoiceType invoiceType, string document)
    {
        var command = new StoreCheckoutCommand(invoiceType, document, [new(1, 1)]);

        ValidationResult result = new StoreCheckoutCommandValidator().Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.CustomerDocumentNumber));
    }

    [Fact]
    public void Checkout_rejects_duplicate_stock_and_more_than_forty_lines()
    {
        var items = Enumerable.Range(1, 41)
            .Select(id => new StoreCheckoutItemCommand(id, 1)).ToList();
        items[40] = new StoreCheckoutItemCommand(1, 1);
        var command = new StoreCheckoutCommand(ElectronicInvoiceType.Receipt, "76543210", items);

        ValidationResult result = new StoreCheckoutCommandValidator().Validate(command);

        Assert.Equal(2, result.Errors.Count(error => error.PropertyName == nameof(command.Items)));
    }

    [Fact]
    public void Checkout_accepts_exactly_forty_distinct_valid_lines()
    {
        var command = new StoreCheckoutCommand(ElectronicInvoiceType.Invoice, "20123456789",
            Enumerable.Range(1, 40).Select(id => new StoreCheckoutItemCommand(id, 1)).ToList());

        Assert.True(new StoreCheckoutCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Purchase_rejects_format_duplicates_and_invalid_amounts()
    {
        RegisterPurchaseItemCommand invalidLine = new(1, "Oro", -1, 0, 0, 0, 0, -1);
        var command = new RegisterPurchaseCommand(1, UtcDate(), "Factura", "F001-1", "pen", 0,
            "Credit", null, null, "Unknown", new string('N', 501), -1, -1, -1,
            [invalidLine, invalidLine]);

        ValidationResult result = new RegisterPurchaseCommandValidator().Validate(command);

        string[] invalidProperties = result.Errors.Select(error => error.PropertyName).ToArray();
        Assert.Contains(nameof(command.Currency), invalidProperties);
        Assert.Contains(nameof(command.ExchangeRate), invalidProperties);
        Assert.Contains(nameof(command.DueDate), invalidProperties);
        Assert.Contains(nameof(command.Status), invalidProperties);
        Assert.Contains(nameof(command.Items), invalidProperties);
        Assert.Contains("Items[0].Quantity", invalidProperties);
        Assert.Contains("Items[0].Price", invalidProperties);
    }

    [Fact]
    public void Purchase_accepts_zero_costs_and_maximum_text_lengths()
    {
        var command = new RegisterPurchaseCommand(1, UtcDate(), new string('T', 30),
            new string('D', 50), "PEN", 1, new string('P', 30), null, null, "Pending",
            new string('N', 500), 0, 0, 0, [new(1, new string('I', 100), 0, 0, 0, 0, 1, 0)]);

        Assert.True(new RegisterPurchaseCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Receipt_rejects_duplicate_item_and_vault_pairs()
    {
        var command = new RegisterGoodsReceiptCommand(1,
            [new(4, 2, 1, 10), new(4, 2, 1, 10)]);

        ValidationResult result = new RegisterGoodsReceiptCommandValidator().Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.Items)
            && error.ErrorMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Manufacturing_rejects_duplicate_materials_and_values_outside_limits()
    {
        var command = new CreateManufacturingOrderCommand(0, 0, 0, new string('N', 501),
            [new ManufacturingMaterialInput(3, 0), new ManufacturingMaterialInput(3, 1)]);

        ValidationResult result = new CreateManufacturingOrderCommandValidator().Validate(command);

        string[] invalidProperties = result.Errors.Select(error => error.PropertyName).ToArray();
        Assert.Contains(nameof(command.ProductId), invalidProperties);
        Assert.Contains(nameof(command.DestinationVaultId), invalidProperties);
        Assert.Contains(nameof(command.Quantity), invalidProperties);
        Assert.Contains(nameof(command.Materials), invalidProperties);
        Assert.Contains("Materials[0].Quantity", invalidProperties);
        Assert.Contains(nameof(command.Notes), invalidProperties);
    }

    [Fact]
    public void Complaint_rejects_invalid_formats_and_missing_minor_representative()
    {
        CreateComplaintCommand command = ValidComplaint() with
        {
            DocumentNumber = "7654 3210",
            Email = "correo-invalido",
            IsMinor = true,
            RepresentativeName = null,
            RepresentativeAddress = null,
            RepresentativePhone = null,
            RepresentativeEmail = "correo-invalido",
            GoodType = "Other",
            ClaimedAmount = -1,
            Type = "Other",
            Detail = "Corto"
        };

        ValidationResult result = new CreateComplaintCommandValidator().Validate(command);

        string[] invalidProperties = result.Errors.Select(error => error.PropertyName).ToArray();
        Assert.Contains(nameof(command.DocumentNumber), invalidProperties);
        Assert.Contains(nameof(command.Email), invalidProperties);
        Assert.Contains(nameof(command.RepresentativeName), invalidProperties);
        Assert.Contains(nameof(command.RepresentativeAddress), invalidProperties);
        Assert.Contains(nameof(command.RepresentativePhone), invalidProperties);
        Assert.Contains(nameof(command.RepresentativeEmail), invalidProperties);
        Assert.Contains(nameof(command.GoodType), invalidProperties);
        Assert.Contains(nameof(command.ClaimedAmount), invalidProperties);
        Assert.Contains(nameof(command.Type), invalidProperties);
        Assert.Contains(nameof(command.Detail), invalidProperties);
    }

    [Fact]
    public void Complaint_accepts_exact_text_limits_and_zero_claimed_amount()
    {
        CreateComplaintCommand command = ValidComplaint() with
        {
            ConsumerName = new string('C', 200),
            GoodDescription = new string('G', 500),
            ClaimedAmount = 0,
            Detail = new string('D', 2000),
            Request = new string('R', 1000)
        };

        Assert.True(new CreateComplaintCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void User_rejects_email_short_password_duplicate_and_unknown_roles()
    {
        var command = new CreateUserCommand("invalid", "", "", "1234567",
            ["Admin", "Admin", "Unknown"]);

        ValidationResult result = new CreateUserCommandValidator().Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.Email));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.FirstName));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.LastName));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.Password));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(command.Roles));
    }

    [Theory]
    [InlineData(0, "PEN")]
    [InlineData(-1, "PEN")]
    [InlineData(10, "pen")]
    [InlineData(10, "PE")]
    [InlineData(10, "PEN1")]
    public void Price_rejects_invalid_amount_or_currency(decimal amount, string currency)
    {
        var command = new SetItemStockPriceCommand(1, amount, currency);

        Assert.False(new SetItemStockPriceCommandValidator().Validate(command).IsValid);
    }

    private static CreateComplaintCommand ValidComplaint() => new(
        "Consumidor", "DNI", "76543210", "Lima", "999999999", "cliente@example.com",
        false, null, null, null, null, "Product", "Anillo", 100, "Claim",
        "Detalle suficientemente extenso", "Solicito el cambio del producto");

    private static DateTime UtcDate() => new(2026, 9, 6, 0, 0, 0, DateTimeKind.Utc);
}
