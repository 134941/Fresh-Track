using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreshTrack.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261222111303_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Username = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                PasswordHash = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Items",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Category = table.Column<int>(type: "INTEGER", nullable: false),
                Location = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                Unit = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                ExpireDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                NotifyDaysBefore = table.Column<int>(type: "INTEGER", nullable: false),
                UsageStatus = table.Column<int>(type: "INTEGER", nullable: false),
                Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Items", x => x.Id);
                table.ForeignKey(
                    name: "FK_Items_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Items_UserId_UsageStatus_ExpireDate_Id",
            table: "Items",
            columns: new[] { "UserId", "UsageStatus", "ExpireDate", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Items");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
