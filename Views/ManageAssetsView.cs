using AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class ManageAssetsView
{
    public static async Task ShowAsync(AssetService service)
    {
        while (true)
        {
            Console.Clear();
            var choice = Screen.Menu("back", "Add", "Update", "Delete");
            if (choice == 0) return;
            if (choice == -1) continue;
            Console.Clear();

            try
            {
                if (choice == 1) await AddAssetView.ShowAsync(service);
                else if (choice == 2) await UpdateAssetView.ShowAsync(service);
                else await DeleteAssetView.ShowAsync(service);
                Screen.Pause();
            }
            catch (OperationCanceledException) { }
        }
    }
}