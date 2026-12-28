using AssetTrackerEF.Services;
using AssetTrackerEF.Views;

var service = new AssetService();

while (true)
{
    Console.Clear();
    Menu.Render();
    var choice = Console.ReadLine();
    if (choice == "3") break;
    Console.Clear();

    try
    {
        switch (choice)
        {
            case "1": await AddAssetView.ShowAsync(service); break;
            case "2": await ListAssetsView.ShowAsync(service); break;
            default: Console.WriteLine("Invalid choice."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey(true);
}