using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComplianceManager.Api.Migrations;

/// <inheritdoc />
public partial class _20261205230318_SimplifiedAttachments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ContentType",
            table: "ObligationAttachments");

        migrationBuilder.DropColumn(
            name: "SizeBytes",
            table: "ObligationAttachments");

        migrationBuilder.DropColumn(
            name: "StoredFileName",
            table: "ObligationAttachments");

        migrationBuilder.DropColumn(
            name: "UploadedAt",
            table: "ObligationAttachments");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ContentType",
            table: "ObligationAttachments",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<long>(
            name: "SizeBytes",
            table: "ObligationAttachments",
            type: "bigint",
            nullable: false,
            defaultValue: 0L);

        migrationBuilder.AddColumn<string>(
            name: "StoredFileName",
            table: "ObligationAttachments",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<DateTime>(
            name: "UploadedAt",
            table: "ObligationAttachments",
            type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
    }
}
