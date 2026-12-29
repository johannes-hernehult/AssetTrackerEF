using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;
using Microsoft.EntityFrameworkCore;

namespace AssetTrackerEF.Views;

public static class UpdateAssetView
{
    public static async Task ShowAsync(AssetService service)
    {
        await ListAssetsView.ShowAsync(service);

        var asset = await service.GetByIdAsync(Input.Number("\nId to update"));
        if (asset is null) { Console.WriteLine("Asset not found."); return; }

        var (types, brands, offices) = await service.GetOptionsAsync();
        var type = types.First(t => t.Id == asset.AssetTypeId);
        // Only types in the same category, since the subclass can't change
        var sameCategory = types.Where(t => t.Category == type.Category).ToList();

        Console.WriteLine("Press Enter to keep the current value.");
        asset.AssetTypeId = Input.Keep("Type", sameCategory, type, t => t.Name).Id;
        asset.BrandId = Input.Keep("Brand", brands, brands.First(b => b.Id == asset.BrandId), b => b.Name).Id;
        asset.OfficeId = Input.Keep("Office", offices, offices.First(o => o.Id == asset.OfficeId), o => o.Name).Id;
        asset.ModelName = Input.Keep("Model", asset.ModelName);

        var serial = Input.Keep("Serial number", asset.SerialNumber);
        while (await service.SerialExistsAsync(serial, asset.Id))
            serial = Input.Text("Already in use. Serial number");
        asset.SerialNumber = serial;

        asset.PurchaseDate = Input.Keep("Purchase date", asset.PurchaseDate);
        while (asset.PurchaseDate > DateOnly.FromDateTime(DateTime.Today))
            asset.PurchaseDate = Input.Date("Can't be in the future. Purchase date");

        asset.PriceUsd = Input.Keep("Price (USD)", asset.PriceUsd);

        asset.WarrantyExpiration = Input.Keep("Warranty expires", asset.WarrantyExpiration);
        while (asset.WarrantyExpiration < asset.PurchaseDate)
            asset.WarrantyExpiration = Input.Date("Can't be before purchase. Warranty expires");

        // "-" is a control value that clears the optional employee field.
        var employee = Input.Optional($"Employee [{asset.EmployeeName}] ('-' to clear)");
        if (employee is not null) asset.EmployeeName = employee == "-" ? null : employee;

        try
        {
            await service.UpdateAsync(asset);
            Console.WriteLine("Asset updated.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Could not save: {ex.InnerException?.Message ?? ex.Message}");
        }
    }
}