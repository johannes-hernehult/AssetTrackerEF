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
            Console.WriteLine($"{"ID",-5}{"Type",-22}{"Brand",-22}{"Model",-20}{"Purchased",-12}Status");
            Console.WriteLine(new string('-', 63));

            foreach (var a in group.OrderBy(a => a.PurchaseDate))
            {
                var status = AssetStatusCalculator.Get(a.PurchaseDate);
                if (status == AssetStatus.Red) Console.ForegroundColor = ConsoleColor.Red;
                if (status == AssetStatus.Yellow) Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine($"{a.Id,-5}{a.AssetType.Name,-22}{a.Brand.Name,-22}{a.ModelName,-20}{a.PurchaseDate.ToString("yyyy-MM-dd"),-12}{status}");
                Console.ResetColor();
            }
        }
    }
}