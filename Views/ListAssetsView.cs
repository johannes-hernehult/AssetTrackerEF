using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class ListAssetsView
{
    public static async Task ShowAsync(AssetService service)
    {
        var assets = await service.GetAllAsync();

        Console.WriteLine($"{"ID",-5}{"Type",-10}{"Brand",-10}{"Model",-20}{"Purchased",-12}");
        Console.WriteLine(new string('-', 57));

        foreach (var a in assets)
            Console.WriteLine($"{a.Id,-5}{a.AssetType.Name,-10}{a.Brand.Name,-10}{a.ModelName,-20}{a.PurchaseDate:yyyy-MM-dd}");
    }
}