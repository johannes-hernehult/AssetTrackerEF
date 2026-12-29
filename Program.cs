using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;
using AssetTrackerEF.Views;

Console.OutputEncoding = System.Text.Encoding.UTF8; // Supports currency symbols and other Unicode output.

var service = new AssetService();

while (true)
{
    Console.Clear();
    var choice = Screen.Menu("exit", "Show all assets", "Manage assets",
        "Manage brands and types", "Offices", "Reports", "Search");
    if (choice == 0) break;
    Console.Clear();

    try
    {
        if (choice == 1)
        {
            await ListAssetsView.ShowAsync(service);
            Screen.Pause();
        }
        else if (choice == 2) await ManageAssetsView.ShowAsync(service);
        else if (choice == 3) await ManageView.ShowAsync();
        else if (choice == 4) await OfficeView.ShowAsync(service);
        else if (choice == 5)
        {
            await ReportsView.ShowAsync(service);
            Screen.Pause();
        }
        else if (choice == 6) await SearchView.ShowAsync(service);
    }
    catch (Exception ex) // Keep the console app running after a database or input error.
    {
        Screen.Pause($"Error: {ex.Message}");
    }
}