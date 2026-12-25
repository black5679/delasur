using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Complaints;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.Domain.Pricing;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.Domain.Receiving;
using DeLaSur.Domain.ReferenceData;
using DeLaSur.Domain.Sales;
using DeLaSur.Domain.Suppliers;
using DeLaSur.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeLaSur.Application.Abstractions.Data;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Item> Items { get; }
    DbSet<ItemStock> ItemStocks { get; }
    DbSet<Vault> Vaults { get; }
    DbSet<VaultType> VaultTypes { get; }
    DbSet<Gem> Gems { get; }
    DbSet<Metal> Metals { get; }
    DbSet<Clarity> Clarities { get; }
    DbSet<Color> Colors { get; }
    DbSet<Cut> Cuts { get; }
    DbSet<GemSubcategory> GemSubcategories { get; }
    DbSet<Purity> Purities { get; }
    DbSet<MetalSubcategory> MetalSubcategories { get; }
    DbSet<Purchase> Purchases { get; }
    DbSet<PurchaseStatus> PurchaseStatuses { get; }
    DbSet<GoodsReceipt> GoodsReceipts { get; }
    DbSet<ElectronicInvoice> ElectronicInvoices { get; }
    DbSet<ElectronicInvoiceStatus> ElectronicInvoiceStatuses { get; }
    DbSet<Sale> Sales { get; }
    DbSet<SalePaymentAttempt> SalePaymentAttempts { get; }
    DbSet<ItemStockPrice> ItemStockPrices { get; }
    DbSet<Supplier> Suppliers { get; }
    DbSet<Product> Products { get; }
    DbSet<ProductMaterial> ProductMaterials { get; }
    DbSet<ProductImage> ProductImages { get; }
    DbSet<ProductType> ProductTypes { get; }
    DbSet<SlotType> SlotTypes { get; }
    DbSet<ManufacturingOrder> ManufacturingOrders { get; }
    DbSet<ManufacturingStatusDefinition> ManufacturingStatuses { get; }
    DbSet<Complaint> Complaints { get; }
    DbSet<ComplaintStatus> ComplaintStatuses { get; }
    DbSet<IdentityDocumentType> IdentityDocumentTypes { get; }
    DbSet<VoucherType> VoucherTypes { get; }
    DbSet<Currency> Currencies { get; }
    DbSet<PaymentTerm> PaymentTerms { get; }
    DbSet<MeasurementUnit> MeasurementUnits { get; }
    DbSet<ProductCollection> ProductCollections { get; }
    DbSet<ProductSubtype> ProductSubtypes { get; }
    DbSet<GemConfigurationType> GemConfigurationTypes { get; }
    DbSet<WeightUnit> WeightUnits { get; }
    DbSet<MaterialShape> MaterialShapes { get; }
    DbSet<MaterialPosition> MaterialPositions { get; }
    DbSet<MaterialType> MaterialTypes { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task AcquireInvoiceSeriesLockAsync(string series, CancellationToken cancellationToken = default);
}


