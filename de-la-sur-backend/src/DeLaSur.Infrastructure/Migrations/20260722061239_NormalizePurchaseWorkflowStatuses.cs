using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class NormalizePurchaseWorkflowStatuses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE [dbo].[Purchase] SET [Status] = 'Pending' WHERE [Status] = 'Draft';");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE [dbo].[Purchase] SET [Status] = 'Draft' WHERE [Status] = 'Pending';");
    }
}