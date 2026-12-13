using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20261211235021_SeparateRecurringObligations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "RecurrenceID",
            table: "Obligations",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "RecurringObligationId",
            table: "Obligations",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "RecurringObligations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OwnerId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                RecurrenceFrequency = table.Column<int>(type: "int", nullable: false),
                isActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecurringObligations", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Obligations_RecurringObligationId",
            table: "Obligations",
            column: "RecurringObligationId");

        migrationBuilder.AddForeignKey(
            name: "FK_Obligations_RecurringObligations_RecurringObligationId",
            table: "Obligations",
            column: "RecurringObligationId",
            principalTable: "RecurringObligations",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Obligations_RecurringObligations_RecurringObligationId",
            table: "Obligations");

        migrationBuilder.DropTable(
            name: "RecurringObligations");

        migrationBuilder.DropIndex(
            name: "IX_Obligations_RecurringObligationId",
            table: "Obligations");

        migrationBuilder.DropColumn(
            name: "RecurrenceID",
            table: "Obligations");

        migrationBuilder.DropColumn(
            name: "RecurringObligationId",
            table: "Obligations");
    }
}
