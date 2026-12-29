using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class OfficeView
{
    public static async Task ShowAsync(AssetService service)
    {
        var (_, _, offices) = await service.GetOptionsAsync();

        while (true)
        {
            Console.Clear();
            var choice = Screen.Menu("back", offices.Select(o => o.Name).ToArray());
            if (choice == 0) return;
            if (choice == -1) continue;

            var office = offices[choice - 1];
            var code = office.CurrencyCode;
            var assets = (await service.GetAllAsync())
                .Where(a => a.OfficeId == office.Id)
                .OrderBy(a => a.AssetType.Category).ThenBy(a => a.PurchaseDate)
                .ToList();

            Console.Clear();
            Console.WriteLine($"{office.Name} ({code})\n");
            Screen.Header($"{"ID",-5}{"Type",-22}{"Brand",-22}{"Model",-22}{"Price",16}  {"Status",-8}");

            for (var i = 0; i < assets.Count; i++)
            {
                var a = assets[i];
                var status = AssetStatusCalculator.Get(a.PurchaseDate);
                var price = CurrencyService.Format(CurrencyService.FromUsd(a.PriceUsd, code), code);
                Screen.Row($"{a.Id,-5}{a.AssetType.Name,-22}{a.Brand.Name,-22}{a.ModelName,-22}{price,16}  {status,-8}",
                    i, Screen.ColorFor(status));
            }

            // Convert the summed USD total once, then format it in the office currency.
            var total = CurrencyService.FromUsd(assets.Sum(a => a.PriceUsd), code);
            Console.WriteLine($"\nTotal office value: {CurrencyService.Format(total, code)}");
            Screen.Pause();
        }
    }
}