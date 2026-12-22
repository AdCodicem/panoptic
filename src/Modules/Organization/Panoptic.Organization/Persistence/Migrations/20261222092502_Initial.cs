using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panoptic.Organization.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261222092502_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "organization");

        migrationBuilder.CreateTable(
            name: "tenants",
            schema: "organization",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tenants", x => x.id);
            });

        migrationBuilder.InsertData(
            schema: "organization",
            table: "tenants",
            columns: new[] { "id", "created_at", "name" },
            values: new object[] { new Guid("01940000-0000-7000-8000-000000000001"), new DateTimeOffset(new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Default" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "tenants",
            schema: "organization");
    }
}
