using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddAutomaticAuditing : Migration
{
    private static readonly string[] AuditedTables =
    [
        "Vault", "Supplier", "SlotType", "Sale", "Purchase", "ProductType", "Product",
        "Metal", "ManufacturingOrder", "ItemStockPrice", "Item", "GoodsReceipt", "Gem",
        "ElectronicInvoice"
    ];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (string table in AuditedTables)
        {
            migrationBuilder.DropColumn(name: "CreatedBy", schema: "dbo", table: table);
            migrationBuilder.DropColumn(name: "UpdatedBy", schema: "dbo", table: table);
            migrationBuilder.AddColumn<int>(name: "CreatedBy", schema: "dbo", table: table, type: "int", nullable: true);
            migrationBuilder.AddColumn<int>(name: "UpdatedBy", schema: "dbo", table: table, type: "int", nullable: true);
        }

        migrationBuilder.Sql("""
            UPDATE invoices
            SET CreatedAt = COALESCE(sales.SaleDate, SYSUTCDATETIME())
            FROM dbo.ElectronicInvoice invoices
            LEFT JOIN dbo.Sale sales ON sales.Id = invoices.SaleId
            WHERE invoices.CreatedAt = '0001-01-01T00:00:00'
            """);

        migrationBuilder.Sql("""
            UPDATE dbo.Sale
            SET CreatedAt = SaleDate
            WHERE CreatedAt = '0001-01-01T00:00:00'
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (string table in AuditedTables)
        {
            migrationBuilder.DropColumn(name: "CreatedBy", schema: "dbo", table: table);
            migrationBuilder.DropColumn(name: "UpdatedBy", schema: "dbo", table: table);
            migrationBuilder.AddColumn<Guid>(name: "CreatedBy", schema: "dbo", table: table, type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "UpdatedBy", schema: "dbo", table: table, type: "uniqueidentifier", nullable: true);
        }
    }
}