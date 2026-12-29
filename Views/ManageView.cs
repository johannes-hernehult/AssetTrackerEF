using AssetTrackerEF.Helpers;
using AssetTrackerEF.Models;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Views;

public static class ManageView
{
    public static async Task ShowAsync()
    {
        var brands = new BrandService();
        var types = new AssetTypeService();

        while (true)
        {
            Console.Clear();
            var choice = Screen.Menu("back", "Brands", "Asset types");
            if (choice == 0) return;
            if (choice == 1) await ManageAsync("Brands", brands, brands.AddAsync);
            if (choice == 2)
                await ManageAsync("Asset types", types, name =>
                    // The add delegate asks for a category before creating the type.
                    types.AddAsync(name, Input.Choose("Category",
                        Enum.GetValues<AssetCategory>().ToList(), c => c.ToString())));
        }
    }

    private static async Task ManageAsync(string title, ILookupService service, Func<string, Task> add)
    {
        while (true)
        {
            Console.Clear();
            var items = await service.GetAllAsync();

            Console.WriteLine(title);
            Screen.Header($"{"ID",-5}{"Name",-22}{"Assets",-8}{"Category",-10}");
            for (var n = 0; n < items.Count; n++)
            {
                var i = items[n];
                Screen.Row($"{i.Id,-5}{i.Name,-22}{i.AssetCount,-8}{i.Info,-10}", n);
            }

            var choice = Screen.Menu("back", "Add", "Rename", "Delete");
            if (choice == 0) return;
            if (choice == -1) continue;

            try
            {
                LookupItem? item = null;
                if (choice != 1)
                {
                    var id = Input.Number("ID");
                    item = items.FirstOrDefault(i => i.Id == id);
                    if (item is null) { Screen.Pause("Not found."); continue; }
                }

                if (choice == 3)
                {
                    if (item!.AssetCount > 0) Screen.Pause("In use, can't delete.");
                    else await service.DeleteAsync(item.Id);
                    continue;
                }

                var name = Input.Text("Name");
                if (name.Length > 20) Screen.Pause("Max 20 characters.");
                else if (await service.NameExistsAsync(name, item?.Id ?? 0)) Screen.Pause("Name already exists.");
                else if (item is null) await add(name); // Add delegate handles brand/type-specific creation.
                else await service.RenameAsync(item.Id, name);
            }
            catch (OperationCanceledException)
            {
                // cancelled, show the list again
            }
        }
    }
}