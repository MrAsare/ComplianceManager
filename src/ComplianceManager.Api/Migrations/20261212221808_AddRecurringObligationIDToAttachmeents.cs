using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20261212221808_AddRecurringObligationIDToAttachmeents : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments");

        migrationBuilder.AlterColumn<int>(
            name: "ObligationId",
            table: "ObligationAttachments",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<int>(
            name: "RecurringObligationId",
            table: "ObligationAttachments",
            type: "int",
            nullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments",
            column: "ObligationId",
            principalTable: "Obligations",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments");

        migrationBuilder.DropColumn(
            name: "RecurringObligationId",
            table: "ObligationAttachments");

        migrationBuilder.AlterColumn<int>(
            name: "ObligationId",
            table: "ObligationAttachments",
            type: "int",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments",
            column: "ObligationId",
            principalTable: "Obligations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
