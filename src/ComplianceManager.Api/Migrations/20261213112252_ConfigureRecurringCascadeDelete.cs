using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20261213112252_ConfigureRecurringCascadeDelete : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments");

        migrationBuilder.DropForeignKey(
            name: "FK_Obligations_RecurringObligations_RecurringObligationId",
            table: "Obligations");

        migrationBuilder.AddForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments",
            column: "ObligationId",
            principalTable: "Obligations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Obligations_RecurringObligations_RecurringObligationId",
            table: "Obligations",
            column: "RecurringObligationId",
            principalTable: "RecurringObligations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments");

        migrationBuilder.DropForeignKey(
            name: "FK_Obligations_RecurringObligations_RecurringObligationId",
            table: "Obligations");

        migrationBuilder.AddForeignKey(
            name: "FK_ObligationAttachments_Obligations_ObligationId",
            table: "ObligationAttachments",
            column: "ObligationId",
            principalTable: "Obligations",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Obligations_RecurringObligations_RecurringObligationId",
            table: "Obligations",
            column: "RecurringObligationId",
            principalTable: "RecurringObligations",
            principalColumn: "Id");
    }
}
