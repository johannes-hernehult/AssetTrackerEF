using AssetTrackerEF.Helpers;
using AssetTrackerEF.Reports;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class ReportsView
{
    public static async Task ShowAsync(AssetService service)
    {
        var assets = await service.GetAllAsync();
        var (_, _, offices) = await service.GetOptionsAsync();

        Console.WriteLine("Offices\n");
        Screen.Header($"{"Office",-22}{"Assets",8}{"Local value",20}{"USD value",18}");
        var summaries = AssetReports.PerOffice(offices, assets);
        for (var i = 0; i < summaries.Count; i++)
        {
            var (office, count, usd) = summaries[i];
            var code = office.CurrencyCode;
            var local = CurrencyService.Format(CurrencyService.FromUsd(usd, code), code);
            Screen.Row($"{office.Name,-22}{count,8}{local,20}{CurrencyService.Format(usd, "USD"),18}", i);
        }
        Console.WriteLine($"\nCompany total: {CurrencyService.Format(assets.Sum(a => a.PriceUsd), "USD")}");

        Console.WriteLine("\nNear or past expiry\n");
        Screen.Header($"{"Brand",-22}{"Model",-22}{"Office",-22}{"Expires",-12}");
        var expiring = AssetReports.NearExpiry(assets); // Includes yellow/red statuses and past expiry.
        for (var i = 0; i < expiring.Count; i++)
        {
            var a = expiring[i];
            var expires = a.PurchaseDate.AddYears(3).ToString("yyyy-MM-dd");
            Screen.Row($"{a.Brand.Name,-22}{a.ModelName,-22}{a.Office.Name,-22}{expires,-12}",
                i, Screen.ColorFor(AssetStatusCalculator.Get(a.PurchaseDate)));
        }

        Console.WriteLine("\nMost expensive\n");
        Screen.Header($"{"Brand",-22}{"Model",-22}{"Office",-22}{"USD",14}");
        var top = AssetReports.MostExpensive(assets);
        for (var i = 0; i < top.Count; i++)
        {
            var a = top[i];
            Screen.Row($"{a.Brand.Name,-22}{a.ModelName,-22}{a.Office.Name,-22}{CurrencyService.Format(a.PriceUsd, "USD"),14}", i);
        }

        ExportView.Offer(
            summaries.Select(s => new OfficeRow(s.Office.Name, s.Count, s.TotalUsd, Math.Round(CurrencyService.FromUsd(s.TotalUsd, s.Office.CurrencyCode), 2), s.Office.CurrencyCode)).ToList(), "office-report");
    }
}