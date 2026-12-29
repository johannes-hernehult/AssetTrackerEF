using AssetTrackerEF.Helpers;
using AssetTrackerEF.Models;
using AssetTrackerEF.Models.Assets;
using AssetTrackerEF.Reports;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class SearchView
{
    public static async Task ShowAsync(AssetService service)
    {
        while (true)
        {
            Console.Clear();
            var choice = Screen.Menu("back", "Search brand", "Search model", "By office",
                "By purchase year", "Expired", "Computers", "Mobile devices", "All assets");
            if (choice == 0) return;
            if (choice == -1) continue;

            try
            {
                var filter = await BuildFilterAsync(service, choice);
                var results = (await service.GetAllAsync()).Where(filter).ToList();
                Show(results);
                if (results.Count > 0)
                    ExportView.Offer(results.Select(AssetRow.From).ToList(), "assets");
                Screen.Pause();
            }
            catch (OperationCanceledException) { }
        }
    }

    private static async Task<Func<Asset, bool>> BuildFilterAsync(AssetService service, int choice)
    {
        const StringComparison ignoreCase = StringComparison.OrdinalIgnoreCase;
        var today = DateOnly.FromDateTime(DateTime.Today);

        // Build a predicate that is applied to the already-loaded asset list.
        switch (choice)
        {
            case 1:
                var brand = Input.Text("Brand");
                return a => a.Brand.Name.Contains(brand, ignoreCase);
            case 2:
                var model = Input.Text("Model");
                return a => a.ModelName.Contains(model, ignoreCase);
            case 3:
                var (_, _, offices) = await service.GetOptionsAsync();
                var office = Input.Choose("Office", offices, o => o.Name);
                return a => a.OfficeId == office.Id;
            case 4:
                var year = Input.Number("Year");
                return a => a.PurchaseDate.Year == year;
            case 5:
                return a => a.PurchaseDate.AddYears(3) <= today;
            case 6:
                return a => a.AssetType.Category == AssetCategory.Computer;
            case 7:
                return a => a.AssetType.Category == AssetCategory.Mobile;
            default:
                return _ => true;
        }
    }

    private static void Show(List<Asset> assets)
    {
        Console.WriteLine($"\n{assets.Count} result(s)\n");
        if (assets.Count == 0) return;

        Screen.Header($"{"ID",-5}{"Type",-22}{"Brand",-22}{"Model",-22}{"Office",-18}{"Purchased",-13}{"Status",-8}");
        for (var i = 0; i < assets.Count; i++)
        {
            var a = assets[i];
            var status = AssetStatusCalculator.Get(a.PurchaseDate);
            var date = a.PurchaseDate.ToString("yyyy-MM-dd");
            Screen.Row($"{a.Id,-5}{a.AssetType.Name,-22}{a.Brand.Name,-22}{a.ModelName,-22}{a.Office.Name,-18}{date,-13}{status,-8}",
                i, Screen.ColorFor(status));
        }
    }
}