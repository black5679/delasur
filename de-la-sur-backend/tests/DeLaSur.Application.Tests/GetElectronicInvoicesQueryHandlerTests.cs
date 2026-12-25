using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Billing.Get;
using DeLaSur.Domain.Billing;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class GetElectronicInvoicesQueryHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Theory]
    [InlineData(ElectronicInvoiceStatusCode.Pending, 1)]
    [InlineData(ElectronicInvoiceStatusCode.Processing, 2)]
    [InlineData(ElectronicInvoiceStatusCode.Accepted, 3)]
    [InlineData(ElectronicInvoiceStatusCode.Rejected, 4)]
    public async Task Filters_invoices_by_status_id(ElectronicInvoiceStatusCode requestedStatus, int statusId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        foreach (ElectronicInvoiceStatusCode status in Enum.GetValues<ElectronicInvoiceStatusCode>())
        {
            context.ElectronicInvoices.Add(new ElectronicInvoice(
                ElectronicInvoiceType.Receipt,
                $"B{ElectronicInvoice.GetStatusId(status):000}",
                1,
                "12345678",
                status.ToString(),
                100m,
                18m,
                status,
                "Test",
                null));
        }
        await context.SaveChangesAsync();

        Result<DeLaSur.Application.Abstractions.Data.PagedResponse<ElectronicInvoiceListResponse>> result =
            await new GetElectronicInvoicesQueryHandler(context).Handle(
                new GetElectronicInvoicesQuery(StatusId: statusId), default);

        ElectronicInvoiceListResponse invoice = Assert.Single(result.Value.Items);
        Assert.True(result.IsSuccess);
        Assert.Equal(requestedStatus, invoice.Status);
    }

    [Theory]
    [InlineData("B001-")]
    [InlineData("B001-0")]
    [InlineData("B001-0000002")]
    [InlineData("B001-00000025")]
    public async Task Finds_invoice_by_formatted_document_number(string search)
    {
        await using ApplicationDbContext context = database.CreateContext();
        context.ElectronicInvoices.Add(new ElectronicInvoice(
            ElectronicInvoiceType.Receipt,
            "B001",
            25,
            "12345678",
            "Cliente de prueba",
            100m,
            18m,
            ElectronicInvoiceStatusCode.Pending,
            "Test",
            null));
        await context.SaveChangesAsync();

        Result<DeLaSur.Application.Abstractions.Data.PagedResponse<ElectronicInvoiceListResponse>> result =
            await new GetElectronicInvoicesQueryHandler(context).Handle(
                new GetElectronicInvoicesQuery(Search: search), default);

        ElectronicInvoiceListResponse invoice = Assert.Single(result.Value.Items);
        Assert.Equal("B001", invoice.Series);
        Assert.Equal(25, invoice.Number);
    }

    [Theory]
    [InlineData("Cliente especial")]
    [InlineData("87654321")]
    public async Task Finds_invoice_by_customer_name_or_document(string search)
    {
        await using ApplicationDbContext context = database.CreateContext();
        context.ElectronicInvoices.AddRange(
            CreateInvoice("B001", 1, "87654321", "Cliente especial"),
            CreateInvoice("B001", 2, "12345678", "Otro cliente"));
        await context.SaveChangesAsync();

        Result<DeLaSur.Application.Abstractions.Data.PagedResponse<ElectronicInvoiceListResponse>> result =
            await new GetElectronicInvoicesQueryHandler(context)
                .Handle(new GetElectronicInvoicesQuery(Search: search), default);

        ElectronicInvoiceListResponse invoice = Assert.Single(result.Value.Items);
        Assert.Equal("Cliente especial", invoice.CustomerName);
    }

    [Fact]
    public async Task Applies_server_side_pagination()
    {
        await using ApplicationDbContext context = database.CreateContext();
        context.ElectronicInvoices.AddRange(
            CreateInvoice("B001", 1, "1", "Cliente 1"),
            CreateInvoice("B001", 2, "2", "Cliente 2"),
            CreateInvoice("B001", 3, "3", "Cliente 3"));
        await context.SaveChangesAsync();

        Result<DeLaSur.Application.Abstractions.Data.PagedResponse<ElectronicInvoiceListResponse>> result =
            await new GetElectronicInvoicesQueryHandler(context)
                .Handle(new GetElectronicInvoicesQuery(Page: 2, PageSize: 2), default);

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Items);
        Assert.Equal(2, result.Value.Page);
        Assert.Equal(2, result.Value.PageSize);
        Assert.Equal(3, result.Value.TotalItems);
    }

    private static ElectronicInvoice CreateInvoice(
        string series, int number, string customerDocument, string customerName) =>
        new(ElectronicInvoiceType.Receipt, series, number, customerDocument, customerName,
            100m, 18m, ElectronicInvoiceStatusCode.Pending, "Test", null);
}
