using DeLaSur.Application.Abstractions.Data;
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
using DeLaSur.Infrastructure.DomainEvents;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System.Data.Common;

namespace DeLaSur.Infrastructure.Database;

public sealed class ApplicationDbContext
    : DbContext, IApplicationDbContext
{
    private readonly IDomainEventsDispatcher domainEventsDispatcher;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IDomainEventsDispatcher domainEventsDispatcher)
        : base(options)
    {
        this.domainEventsDispatcher = domainEventsDispatcher;
    }
    public DbSet<User> Users { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<ItemStock> ItemStocks { get; set; }
    public DbSet<Vault> Vaults { get; set; }
    public DbSet<VaultType> VaultTypes { get; set; }
    public DbSet<Gem> Gems { get; set; }
    public DbSet<Metal> Metals { get; set; }
    public DbSet<Clarity> Clarities { get; set; }
    public DbSet<Color> Colors { get; set; }
    public DbSet<Cut> Cuts { get; set; }
    public DbSet<GemSubcategory> GemSubcategories { get; set; }
    public DbSet<Purity> Purities { get; set; }
    public DbSet<MetalSubcategory> MetalSubcategories { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<PurchaseStatus> PurchaseStatuses { get; set; }
    public DbSet<GoodsReceipt> GoodsReceipts { get; set; }
    public DbSet<ElectronicInvoice> ElectronicInvoices { get; set; }
    public DbSet<ElectronicInvoiceStatus> ElectronicInvoiceStatuses { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SalePaymentAttempt> SalePaymentAttempts { get; set; }
    public DbSet<ItemStockPrice> ItemStockPrices { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductMaterial> ProductMaterials { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<ProductType> ProductTypes { get; set; }
    public DbSet<SlotType> SlotTypes { get; set; }
    public DbSet<ManufacturingOrder> ManufacturingOrders { get; set; }
    public DbSet<ManufacturingStatusDefinition> ManufacturingStatuses { get; set; }
    public DbSet<Complaint> Complaints { get; set; }
    public DbSet<ComplaintStatus> ComplaintStatuses { get; set; }
    public DbSet<IdentityDocumentType> IdentityDocumentTypes { get; set; }
    public DbSet<VoucherType> VoucherTypes { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<PaymentTerm> PaymentTerms { get; set; }
    public DbSet<MeasurementUnit> MeasurementUnits { get; set; }
    public DbSet<ProductCollection> ProductCollections { get; set; }
    public DbSet<ProductSubtype> ProductSubtypes { get; set; }
    public DbSet<GemConfigurationType> GemConfigurationTypes { get; set; }
    public DbSet<WeightUnit> WeightUnits { get; set; }
    public DbSet<MaterialShape> MaterialShapes { get; set; }
    public DbSet<MaterialPosition> MaterialPositions { get; set; }
    public DbSet<MaterialType> MaterialTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        if (Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite")
        {
            modelBuilder.Entity<ItemStock>().Property(stock => stock.RowVersion)
                .IsConcurrencyToken().ValueGeneratedNever();
        }
        foreach (IMutableEntityType entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(entity.DisplayName());
        }
        modelBuilder.Entity<UserRoleAssignment>().ToTable("UserRole");
        modelBuilder.HasDefaultSchema(Schemas.Default);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int result = await base.SaveChangesAsync(cancellationToken);

        await PublishDomainEventsAsync();

        return result;
    }

    private async Task PublishDomainEventsAsync()
    {
        var domainEvents = ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                List<IDomainEvent> domainEvents = entity.DomainEvents;

                entity.ClearDomainEvents();

                return domainEvents;
            })
            .ToList();

        await domainEventsDispatcher.DispatchAsync(domainEvents);
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return await Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task AcquireInvoiceSeriesLockAsync(
        string series, CancellationToken cancellationToken = default)
    {
        IDbContextTransaction transaction = Database.CurrentTransaction
            ?? throw new InvalidOperationException("An active transaction is required to lock an invoice series.");

        if (!Database.IsSqlServer())
        {
            return;
        }

        // EF Core has no API for SQL Server application locks. This transaction-owned lock
        // serializes MAX + 1 allocation per invoice series across backend instances.
        await using DbCommand command = Database.GetDbConnection().CreateCommand();
        command.Transaction = transaction.GetDbTransaction();
        command.CommandText = """
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock
                @Resource = @resource,
                @LockMode = 'Exclusive',
                @LockOwner = 'Transaction',
                @LockTimeout = 15000;
            SELECT @result;
            """;
        DbParameter resource = command.CreateParameter();
        resource.ParameterName = "@resource";
        resource.Value = $"DeLaSur:ElectronicInvoice:{series}";
        command.Parameters.Add(resource);

        object? scalar = await command.ExecuteScalarAsync(cancellationToken);
        int result = Convert.ToInt32(scalar, System.Globalization.CultureInfo.InvariantCulture);
        if (result < 0)
        {
            throw new TimeoutException($"Could not acquire the invoice sequence lock for series '{series}'.");
        }
    }

    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            string path = Path.Combine(Directory.GetCurrentDirectory(), "../DeLaSur.Api");
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(path)
                .AddJsonFile("appsettings.Development.json")
                .Build();

            string? connectionString = configuration.GetConnectionString("Database");
            optionsBuilder.UseSqlServer(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}


