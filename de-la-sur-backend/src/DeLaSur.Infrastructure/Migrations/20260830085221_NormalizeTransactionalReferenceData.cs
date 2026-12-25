using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // EF-generated migration metadata uses constant arrays

namespace DeLaSur.Infrastructure.Migrations;
    /// <inheritdoc />
    public partial class NormalizeTransactionalReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DocumentType",
                schema: "dbo",
                table: "Supplier",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentTerm",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentType",
                schema: "dbo",
                table: "Complaint",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.CreateTable(
                name: "ComplaintStatus",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsFinal = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplaintStatus", x => x.Id);
                    table.UniqueConstraint("AK_ComplaintStatus_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Currency",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currency", x => x.Id);
                    table.UniqueConstraint("AK_Currency_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "IdentityDocumentType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IdentityDocumentType", x => x.Id);
                    table.UniqueConstraint("AK_IdentityDocumentType_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "PaymentTerm",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTerm", x => x.Id);
                    table.UniqueConstraint("AK_PaymentTerm_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "VoucherType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VoucherType", x => x.Id);
                    table.UniqueConstraint("AK_VoucherType_Code", x => x.Code);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "ComplaintStatus",
                columns: new[] { "Id", "Code", "IsActive", "IsFinal", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Pending", true, false, "Pendiente", 1 },
                    { 2, "Answered", true, true, "Respondido", 2 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Currency",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "PEN", true, "Sol peruano", 1 },
                    { 2, "USD", true, "Dólar estadounidense", 2 },
                    { 3, "EUR", true, "Euro", 3 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "IdentityDocumentType",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "DNI", true, "Documento Nacional de Identidad", 1 },
                    { 2, "CE", true, "Carné de Extranjería", 2 },
                    { 3, "PASAPORTE", true, "Pasaporte", 3 },
                    { 4, "RUC", true, "Registro Único de Contribuyentes", 4 },
                    { 5, "OTRO", true, "Otro", 5 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "PaymentTerm",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Cash", true, "Contado", 1 },
                    { 2, "Credit", true, "Crédito", 2 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "VoucherType",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Factura", true, "Factura", 1 },
                    { 2, "Boleta", true, "Boleta de venta", 2 },
                    { 3, "Recibo", true, "Recibo", 3 },
                    { 4, "NotaCredito", true, "Nota de crédito", 4 },
                    { 5, "Otro", true, "Otro comprobante", 5 }
                });

            migrationBuilder.Sql("""
                INSERT INTO [dbo].[IdentityDocumentType] ([Code], [Name], [SortOrder], [IsActive])
                SELECT source.[Code], source.[Code], 100, 0
                FROM (SELECT DISTINCT [DocumentType] AS [Code] FROM [dbo].[Supplier]
                      UNION SELECT DISTINCT [DocumentType] FROM [dbo].[Complaint]) source
                WHERE source.[Code] IS NOT NULL AND NOT EXISTS
                    (SELECT 1 FROM [dbo].[IdentityDocumentType] target WHERE target.[Code] = source.[Code]);

                INSERT INTO [dbo].[VoucherType] ([Code], [Name], [SortOrder], [IsActive])
                SELECT DISTINCT source.[DocumentType], source.[DocumentType], 100, 0 FROM [dbo].[Purchase] source
                WHERE NOT EXISTS (SELECT 1 FROM [dbo].[VoucherType] target WHERE target.[Code] = source.[DocumentType]);

                INSERT INTO [dbo].[Currency] ([Code], [Name], [SortOrder], [IsActive])
                SELECT source.[Code], source.[Code], 100, 0
                FROM (SELECT DISTINCT [Currency] AS [Code] FROM [dbo].[Purchase]
                      UNION SELECT DISTINCT [Currency] FROM [dbo].[ItemStockPrice]
                      UNION SELECT DISTINCT [Currency] FROM [dbo].[SalePaymentAttempt]) source
                WHERE source.[Code] IS NOT NULL AND NOT EXISTS
                    (SELECT 1 FROM [dbo].[Currency] target WHERE target.[Code] = source.[Code]);

                INSERT INTO [dbo].[PaymentTerm] ([Code], [Name], [SortOrder], [IsActive])
                SELECT DISTINCT source.[PaymentTerm], source.[PaymentTerm], 100, 0 FROM [dbo].[Purchase] source
                WHERE NOT EXISTS (SELECT 1 FROM [dbo].[PaymentTerm] target WHERE target.[Code] = source.[PaymentTerm]);

                INSERT INTO [dbo].[ComplaintStatus] ([Code], [Name], [SortOrder], [IsFinal], [IsActive])
                SELECT DISTINCT source.[Status], source.[Status], 100, 0, 0 FROM [dbo].[Complaint] source
                WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ComplaintStatus] target WHERE target.[Code] = source.[Status]);
                """);

            migrationBuilder.CreateIndex(
                name: "IX_SalePaymentAttempt_Currency",
                schema: "dbo",
                table: "SalePaymentAttempt",
                column: "Currency");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_Currency",
                schema: "dbo",
                table: "Purchase",
                column: "Currency");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_DocumentType",
                schema: "dbo",
                table: "Purchase",
                column: "DocumentType");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_PaymentTerm",
                schema: "dbo",
                table: "Purchase",
                column: "PaymentTerm");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStockPrice_Currency",
                schema: "dbo",
                table: "ItemStockPrice",
                column: "Currency");

            migrationBuilder.CreateIndex(
                name: "IX_Complaint_DocumentType",
                schema: "dbo",
                table: "Complaint",
                column: "DocumentType");

            migrationBuilder.CreateIndex(
                name: "IX_Complaint_Status",
                schema: "dbo",
                table: "Complaint",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaint_ComplaintStatus_Status",
                schema: "dbo",
                table: "Complaint",
                column: "Status",
                principalSchema: "dbo",
                principalTable: "ComplaintStatus",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaint_IdentityDocumentType_DocumentType",
                schema: "dbo",
                table: "Complaint",
                column: "DocumentType",
                principalSchema: "dbo",
                principalTable: "IdentityDocumentType",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStockPrice_Currency_Currency",
                schema: "dbo",
                table: "ItemStockPrice",
                column: "Currency",
                principalSchema: "dbo",
                principalTable: "Currency",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_Currency_Currency",
                schema: "dbo",
                table: "Purchase",
                column: "Currency",
                principalSchema: "dbo",
                principalTable: "Currency",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_PaymentTerm_PaymentTerm",
                schema: "dbo",
                table: "Purchase",
                column: "PaymentTerm",
                principalSchema: "dbo",
                principalTable: "PaymentTerm",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_VoucherType_DocumentType",
                schema: "dbo",
                table: "Purchase",
                column: "DocumentType",
                principalSchema: "dbo",
                principalTable: "VoucherType",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalePaymentAttempt_Currency_Currency",
                schema: "dbo",
                table: "SalePaymentAttempt",
                column: "Currency",
                principalSchema: "dbo",
                principalTable: "Currency",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Supplier_IdentityDocumentType_DocumentType",
                schema: "dbo",
                table: "Supplier",
                column: "DocumentType",
                principalSchema: "dbo",
                principalTable: "IdentityDocumentType",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaint_ComplaintStatus_Status",
                schema: "dbo",
                table: "Complaint");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaint_IdentityDocumentType_DocumentType",
                schema: "dbo",
                table: "Complaint");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemStockPrice_Currency_Currency",
                schema: "dbo",
                table: "ItemStockPrice");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_Currency_Currency",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_PaymentTerm_PaymentTerm",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_VoucherType_DocumentType",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropForeignKey(
                name: "FK_SalePaymentAttempt_Currency_Currency",
                schema: "dbo",
                table: "SalePaymentAttempt");

            migrationBuilder.DropForeignKey(
                name: "FK_Supplier_IdentityDocumentType_DocumentType",
                schema: "dbo",
                table: "Supplier");

            migrationBuilder.DropTable(
                name: "ComplaintStatus",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Currency",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "IdentityDocumentType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PaymentTerm",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "VoucherType",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_SalePaymentAttempt_Currency",
                schema: "dbo",
                table: "SalePaymentAttempt");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_Currency",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_DocumentType",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_PaymentTerm",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropIndex(
                name: "IX_ItemStockPrice_Currency",
                schema: "dbo",
                table: "ItemStockPrice");

            migrationBuilder.DropIndex(
                name: "IX_Complaint_DocumentType",
                schema: "dbo",
                table: "Complaint");

            migrationBuilder.DropIndex(
                name: "IX_Complaint_Status",
                schema: "dbo",
                table: "Complaint");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentType",
                schema: "dbo",
                table: "Supplier",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentTerm",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentType",
                schema: "dbo",
                table: "Complaint",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);
        }
    }
