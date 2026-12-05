using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20261116104231_AddObligationAttachments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ObligationAttachments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ObligationId = table.Column<int>(type: "int", nullable: false),
                StoredFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObligationAttachments", x => x.Id);
                table.ForeignKey(
                    name: "FK_ObligationAttachments_Obligations_ObligationId",
                    column: x => x.ObligationId,
                    principalTable: "Obligations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ObligationAttachments_ObligationId",
            table: "ObligationAttachments",
            column: "ObligationId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ObligationAttachments");
    }
}
