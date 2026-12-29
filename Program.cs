using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;
using AssetTrackerEF.Views;

var service = new AssetService();

while (true)
{
    Console.Clear();
    var choice = Screen.Menu("exit", "Show all assets", "Manage assets", "Manage brands and types");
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
    }
    catch (Exception ex)
    {
        Screen.Pause($"Error: {ex.Message}");
    }
}