using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class ExportView
{
    public static void Offer<T>(List<T> rows, string name)
    {
        Console.WriteLine("\nExport?");
        var choice = Screen.Menu("skip", "TXT", "CSV", "JSON");
        // 0 means skip; -1 means invalid input.
        if (choice < 1) return;

        string[] extensions = ["txt", "csv", "json"];
        Console.WriteLine($"Saved to {ExportService.Save(rows, name, extensions[choice - 1])}");
    }
}