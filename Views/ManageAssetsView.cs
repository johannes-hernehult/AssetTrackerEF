using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class ManageAssetsView
{
    public static async Task ShowAsync(AssetService service)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("1. Add\n2. Update\n3. Delete\n4. Back");
            var choice = Console.ReadLine();
            if (choice == "4") return;
            Console.Clear();

            switch (choice)
            {
                case "1": await AddAssetView.ShowAsync(service); break;
                case "2": await UpdateAssetView.ShowAsync(service); break;
                case "3": await DeleteAssetView.ShowAsync(service); break;
                default: continue;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }
    }
}