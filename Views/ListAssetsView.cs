using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class ListAssetsView
{
    public static async Task ShowAsync(AssetService service)
    {
        var assets = await service.GetAllAsync();

        foreach (var group in assets.GroupBy(a => a.AssetType.Category).OrderBy(g => g.Key))
        {
            Console.WriteLine($"\n{group.Key}");
            Screen.Header($"{"ID",-5}{"Type",-22}{"Brand",-22}{"Model",-22}{"Purchased",-13}{"Status",-8}");

            var index = 0;
            foreach (var a in group.OrderBy(a => a.PurchaseDate))
            {
                var status = AssetStatusCalculator.Get(a.PurchaseDate);
                ConsoleColor? color = status switch
                {
                    AssetStatus.Red => ConsoleColor.Red,
                    AssetStatus.Yellow => ConsoleColor.Yellow,
                    _ => null
                };

                var date = a.PurchaseDate.ToString("yyyy-MM-dd");
                Screen.Row($"{a.Id,-5}{a.AssetType.Name,-22}{a.Brand.Name,-22}{a.ModelName,-22}{date,-13}{status,-8}",
                    index++, color);
            }
        }
    }
}