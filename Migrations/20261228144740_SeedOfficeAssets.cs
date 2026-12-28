using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AssetTrackerEF.Migrations
{
    /// <inheritdoc />
    public partial class SeedOfficeAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AssetTypes",
                columns: new[] { "Id", "Category", "Name" },
                values: new object[,]
                {
                    { 5, 2, "Printer" },
                    { 6, 2, "Monitor" },
                    { 7, 2, "Other" }
                });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Name" },
                values: new object[] { 5, "HP" });

            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "Id", "AssetTypeId", "BrandId", "Discriminator", "EmployeeName", "ModelName", "OfficeId", "PriceUsd", "PurchaseDate", "SerialNumber", "WarrantyExpiration" },
                values: new object[,]
                {
                    { 17, 5, 5, "OfficeAsset", null, "LaserJet Pro", 1, 350m, new DateOnly(2024, 2, 15), "SN-017", new DateOnly(2026, 2, 15) },
                    { 18, 5, 5, "OfficeAsset", null, "OfficeJet 9010", 2, 250m, new DateOnly(2025, 3, 1), "SN-018", new DateOnly(2027, 3, 1) },
                    { 19, 5, 4, "OfficeAsset", null, "Xpress M2070", 3, 200m, new DateOnly(2024, 2, 15), "SN-019", new DateOnly(2026, 2, 15) },
                    { 20, 5, 5, "OfficeAsset", null, "Color LaserJet", 4, 500m, new DateOnly(2025, 3, 1), "SN-020", new DateOnly(2027, 3, 1) },
                    { 21, 6, 1, "OfficeAsset", null, "ThinkVision T27", 2, 300m, new DateOnly(2024, 5, 10), "SN-021", new DateOnly(2026, 5, 10) },
                    { 22, 6, 3, "OfficeAsset", null, "ProArt PA278", 3, 400m, new DateOnly(2026, 2, 1), "SN-022", new DateOnly(2028, 2, 1) },
                    { 23, 6, 4, "OfficeAsset", null, "ViewFinity S8", 4, 450m, new DateOnly(2024, 5, 10), "SN-023", new DateOnly(2026, 5, 10) },
                    { 24, 6, 5, "OfficeAsset", null, "E24 G5", 1, 200m, new DateOnly(2026, 2, 1), "SN-024", new DateOnly(2028, 2, 1) },
                    { 25, 7, 1, "OfficeAsset", null, "ThinkSmart Hub", 3, 900m, new DateOnly(2025, 3, 1), "SN-025", new DateOnly(2027, 3, 1) },
                    { 26, 7, 2, "OfficeAsset", null, "Apple TV 4K", 4, 150m, new DateOnly(2024, 2, 15), "SN-026", new DateOnly(2026, 2, 15) },
                    { 27, 7, 3, "OfficeAsset", null, "RT-AX88U Router", 1, 250m, new DateOnly(2025, 3, 1), "SN-027", new DateOnly(2027, 3, 1) },
                    { 28, 7, 5, "OfficeAsset", null, "ScanJet Pro", 2, 400m, new DateOnly(2024, 2, 15), "SN-028", new DateOnly(2026, 2, 15) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "AssetTypes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AssetTypes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AssetTypes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Brands",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2024, 5, 10), new DateOnly(2026, 5, 10) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2026, 2, 1), new DateOnly(2028, 2, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 2, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 3, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 4, new DateOnly(2025, 3, 1), new DateOnly(2027, 3, 1) });

            migrationBuilder.UpdateData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "OfficeId", "PurchaseDate", "WarrantyExpiration" },
                values: new object[] { 1, new DateOnly(2024, 2, 15), new DateOnly(2026, 2, 15) });
        }
    }
}
