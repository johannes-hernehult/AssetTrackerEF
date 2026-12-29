using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;
using Microsoft.EntityFrameworkCore;

namespace AssetTrackerEF.Views;

public static class AddAssetView
{
    public static async Task ShowAsync(AssetService service)
    {
        var (types, brands, offices) = await service.GetOptionsAsync();
        
        if (types.Count == 0 || brands.Count == 0)
        {
            Console.WriteLine("Add a brand and an asset type first.");
            return;
        }

        var type = Input.Choose("Type", types, t => t.Name);
        var brand = Input.Choose("Brand", brands, b => b.Name);
        var office = Input.Choose("Office", offices, o => o.Name);
        var model = Input.Text("Model");

        var serial = Input.Text("Serial number");
        while (await service.SerialExistsAsync(serial))
            serial = Input.Text("Already in use. Serial number");

        var purchased = Input.Date("Purchase date");
        while (purchased > DateOnly.FromDateTime(DateTime.Today))
            purchased = Input.Date("Can't be in the future. Purchase date");

        var price = Input.Price("Price (USD)");

        var warranty = Input.Date("Warranty expires");
        while (warranty < purchased)
            warranty = Input.Date("Can't be before purchase. Warranty expires");

        var employee = Input.Optional("Employee (optional)");

        try
        {
            await service.AddAsync(type, model, serial, purchased, price, warranty, brand.Id, office.Id, employee);
            Console.WriteLine("Asset added.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Could not save: {ex.InnerException?.Message ?? ex.Message}");
        }
    }
}