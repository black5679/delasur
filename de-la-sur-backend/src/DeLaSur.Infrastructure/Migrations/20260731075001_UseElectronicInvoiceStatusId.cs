using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class UseElectronicInvoiceStatusId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ElectronicInvoice_ElectronicInvoiceStatus_Status",
            schema: "dbo",
            table: "ElectronicInvoice");
        migrationBuilder.DropIndex(
            name: "IX_ElectronicInvoice_Status",
            schema: "dbo",
            table: "ElectronicInvoice");
        migrationBuilder.AddColumn<int>(
            name: "StatusId",
            schema: "dbo",
            table: "ElectronicInvoice",
            type: "int",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE invoices
            SET StatusId = statuses.Id
            FROM dbo.ElectronicInvoice invoices
            INNER JOIN dbo.ElectronicInvoiceStatus statuses ON statuses.Code = invoices.Status
            """);

        migrationBuilder.AlterColumn<int>(
            name: "StatusId",
            schema: "dbo",
            table: "ElectronicInvoice",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);
        migrationBuilder.DropColumn(
            name: "Status",
            schema: "dbo",
            table: "ElectronicInvoice");
        migrationBuilder.CreateIndex(
            name: "IX_ElectronicInvoice_StatusId",
            schema: "dbo",
            table: "ElectronicInvoice",
            column: "StatusId");
        migrationBuilder.AddForeignKey(
            name: "FK_ElectronicInvoice_ElectronicInvoiceStatus_StatusId",
            schema: "dbo",
            table: "ElectronicInvoice",
            column: "StatusId",
            principalSchema: "dbo",
            principalTable: "ElectronicInvoiceStatus",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ElectronicInvoice_ElectronicInvoiceStatus_StatusId",
            schema: "dbo",
            table: "ElectronicInvoice");
        migrationBuilder.DropIndex(
            name: "IX_ElectronicInvoice_StatusId",
            schema: "dbo",
            table: "ElectronicInvoice");
        migrationBuilder.AddColumn<string>(
            name: "Status",
            schema: "dbo",
            table: "ElectronicInvoice",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE invoices
            SET Status = statuses.Code
            FROM dbo.ElectronicInvoice invoices
            INNER JOIN dbo.ElectronicInvoiceStatus statuses ON statuses.Id = invoices.StatusId
            """);

        migrationBuilder.AlterColumn<string>(
            name: "Status",
            schema: "dbo",
            table: "ElectronicInvoice",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20,
            oldNullable: true);
        migrationBuilder.DropColumn(
            name: "StatusId",
            schema: "dbo",
            table: "ElectronicInvoice");
        migrationBuilder.CreateIndex(
            name: "IX_ElectronicInvoice_Status",
            schema: "dbo",
            table: "ElectronicInvoice",
            column: "Status");
        migrationBuilder.AddForeignKey(
            name: "FK_ElectronicInvoice_ElectronicInvoiceStatus_Status",
            schema: "dbo",
            table: "ElectronicInvoice",
            column: "Status",
            principalSchema: "dbo",
            principalTable: "ElectronicInvoiceStatus",
            principalColumn: "Code",
            onDelete: ReferentialAction.Restrict);
    }
}