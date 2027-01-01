using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20270101181025_CascadeRecurringDeletion : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ObligationAttachments_RecurringObligations_RecurringObligationId",
            table: "ObligationAttachments");

        migrationBuilder.AddForeignKey(
            name: "FK_ObligationAttachments_RecurringObligations_RecurringObligationId",
            table: "ObligationAttachments",
            column: "RecurringObligationId",
            principalTable: "RecurringObligations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ObligationAttachments_RecurringObligations_RecurringObligationId",
            table: "ObligationAttachments");

        migrationBuilder.AddForeignKey(
            name: "FK_ObligationAttachments_RecurringObligations_RecurringObligationId",
            table: "ObligationAttachments",
            column: "RecurringObligationId",
            principalTable: "RecurringObligations",
            principalColumn: "Id");
    }
}
