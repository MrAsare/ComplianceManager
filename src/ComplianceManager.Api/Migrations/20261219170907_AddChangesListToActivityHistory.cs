using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20261219170907_AddChangesListToActivityHistory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Changes",
            table: "ActivityHistory",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Changes",
            table: "ActivityHistory");
    }
}
