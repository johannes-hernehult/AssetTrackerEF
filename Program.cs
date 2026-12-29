using AssetTrackerEF.Services;
using AssetTrackerEF.Views;

var service = new AssetService();

while (true)
{
    Console.Clear();
    Menu.Render();
    var choice = Console.ReadLine();
    if (choice == "4") break;
    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1": await ListAssetsView.ShowAsync(service); break;
            case "2": await ManageAssetsView.ShowAsync(service); continue;
            case "3": await ManageView.ShowAsync(); continue;
            default: continue;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey(true);
}