using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20261215180934_DueDateToDateOnly : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsRecurring",
            table: "Obligations");

        migrationBuilder.DropColumn(
            name: "RecurrenceFrequency",
            table: "Obligations");

        migrationBuilder.RenameColumn(
            name: "isActive",
            table: "RecurringObligations",
            newName: "IsActive");

        migrationBuilder.AlterColumn<DateOnly>(
            name: "DueOn",
            table: "RecurringObligations",
            type: "date",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2");

        migrationBuilder.AlterColumn<DateOnly>(
            name: "DueOn",
            table: "Obligations",
            type: "date",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2");

        migrationBuilder.CreateIndex(
            name: "IX_ObligationAttachments_RecurringObligationId",
            table: "ObligationAttachments",
            column: "RecurringObligationId");

        migrationBuilder.AddForeignKey(
            name: "FK_ObligationAttachments_RecurringObligations_RecurringObligationId",
            table: "ObligationAttachments",
            column: "RecurringObligationId",
            principalTable: "RecurringObligations",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ObligationAttachments_RecurringObligations_RecurringObligationId",
            table: "ObligationAttachments");

        migrationBuilder.DropIndex(
            name: "IX_ObligationAttachments_RecurringObligationId",
            table: "ObligationAttachments");

        migrationBuilder.RenameColumn(
            name: "IsActive",
            table: "RecurringObligations",
            newName: "isActive");

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueOn",
            table: "RecurringObligations",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(DateOnly),
            oldType: "date");

        migrationBuilder.AlterColumn<DateTime>(
            name: "DueOn",
            table: "Obligations",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(DateOnly),
            oldType: "date");

        migrationBuilder.AddColumn<bool>(
            name: "IsRecurring",
            table: "Obligations",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "RecurrenceFrequency",
            table: "Obligations",
            type: "nvarchar(max)",
            nullable: true);
    }
}
