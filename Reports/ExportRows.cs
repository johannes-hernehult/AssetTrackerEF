using AssetTrackerEF.Models.Assets;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Reports;

public record OfficeRow(string Office, int Assets, decimal TotalUsd, decimal TotalLocal, string Currency);

public record AssetRow(int Id, string Type, string Brand, string Model, string Office,
    string Serial, string Purchased, decimal PriceUsd, decimal LocalPrice, string Currency, string Status)
{
    public static AssetRow From(Asset a) => new(
        a.Id, a.AssetType.Name, a.Brand.Name, a.ModelName, a.Office.Name, a.SerialNumber,
        a.PurchaseDate.ToString("yyyy-MM-dd"), a.PriceUsd,
        Math.Round(CurrencyService.FromUsd(a.PriceUsd, a.Office.CurrencyCode), 2), // Export local price to two decimals.
        a.Office.CurrencyCode, AssetStatusCalculator.Get(a.PurchaseDate).ToString());
}