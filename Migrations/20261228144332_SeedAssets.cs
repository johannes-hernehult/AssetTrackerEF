using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AssetTrackerEF.Migrations
{
    /// <inheritdoc />
    public partial class SeedAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "Id", "AssetTypeId", "BrandId", "Discriminator", "EmployeeName", "ModelName", "OfficeId", "PriceUsd", "PurchaseDate", "SerialNumber", "WarrantyExpiration" },
                values: new object[,]
                {
                    { 1, 1, 1, "ComputerAsset", null, "ThinkPad X1", 3, 1500m, new DateOnly(2026, 2, 1), "SN-001", new DateOnly(2028, 2, 1) },
                    { 2, 2, 1, "ComputerAsset", null, "ThinkCentre M90", 4, 1100m, new DateOnly(2024, 5, 10), "SN-002", new DateOnly(2026, 5, 10) },
                    { 3, 3, 1, "MobileAsset", null, "ThinkPhone", 1, 700m, new DateOnly(2026, 2, 1), "SN-003", new DateOnly(2028, 2, 1) },
                    { 4, 4, 1, "MobileAsset", null, "Tab P12", 2, 400m, new DateOnly(2024, 5, 10), "SN-004", new DateOnly(2026, 5, 10) },
                    { 5, 1, 2, "ComputerAsset", null, "MacBook Pro", 4, 2000m, new DateOnly(2024, 2, 15), "SN-005", new DateOnly(2026, 2, 15) },
                    { 6, 2, 2, "ComputerAsset", null, "iMac", 1, 1500m, new DateOnly(2025, 3, 1), "SN-006", new DateOnly(2027, 3, 1) },
                    { 7, 3, 2, "MobileAsset", null, "iPhone 15", 2, 900m, new DateOnly(2024, 2, 15), "SN-007", new DateOnly(2026, 2, 15) },
                    { 8, 4, 2, "MobileAsset", null, "iPad Air", 3, 650m, new DateOnly(2025, 3, 1), "SN-008", new DateOnly(2027, 3, 1) },
                    { 9, 1, 3, "ComputerAsset", null, "ZenBook 14", 1, 1100m, new DateOnly(2024, 5, 10), "SN-009", new DateOnly(2026, 5, 10) },
                    { 10, 2, 3, "ComputerAsset", null, "ROG Station", 2, 2200m, new DateOnly(2026, 2, 1), "SN-010", new DateOnly(2028, 2, 1) },
                    { 11, 3, 3, "MobileAsset", null, "Zenfone 10", 3, 700m, new DateOnly(2024, 5, 10), "SN-011", new DateOnly(2026, 5, 10) },
                    { 12, 4, 3, "MobileAsset", null, "ZenPad", 4, 300m, new DateOnly(2026, 2, 1), "SN-012", new DateOnly(2028, 2, 1) },
                    { 13, 1, 4, "ComputerAsset", null, "Galaxy Book4", 2, 1200m, new DateOnly(2025, 3, 1), "SN-013", new DateOnly(2027, 3, 1) },
                    { 14, 2, 4, "ComputerAsset", null, "Galaxy AIO", 3, 1000m, new DateOnly(2024, 2, 15), "SN-014", new DateOnly(2026, 2, 15) },
                    { 15, 3, 4, "MobileAsset", null, "Galaxy S24", 4, 850m, new DateOnly(2025, 3, 1), "SN-015", new DateOnly(2027, 3, 1) },
                    { 16, 4, 4, "MobileAsset", null, "Galaxy Tab S9", 1, 800m, new DateOnly(2024, 2, 15), "SN-016", new DateOnly(2026, 2, 15) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 16);
        }
    }
}
