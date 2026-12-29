using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;
using Microsoft.EntityFrameworkCore;

namespace AssetTrackerEF.Views;

public static class DeleteAssetView
{
    public static async Task ShowAsync(AssetService service)
    {
        await ListAssetsView.ShowAsync(service);

        var asset = await service.GetByIdAsync(Input.Number("\nId to delete"));
        if (asset is null) { Console.WriteLine("Asset not found."); return; }

        var answer = Input.Optional($"Delete {asset.ModelName} ({asset.SerialNumber})? (y/n)");
        if (answer?.ToLower() != "y") { Console.WriteLine("Cancelled."); return; }

        try
        {
            await service.DeleteAsync(asset);
            Console.WriteLine("Asset deleted.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Could not delete: {ex.InnerException?.Message ?? ex.Message}");
        }
    }
}