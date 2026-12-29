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
            Console.WriteLine("1. Brands\n2. Asset types\n3. Back");

            switch (Console.ReadLine())
            {
                case "1":
                    await ManageAsync("Brands", brands, brands.AddAsync);
                    break;
                case "2":
                    await ManageAsync("Asset types", types, name =>
                        types.AddAsync(name, Input.Choose("Category",
                            Enum.GetValues<AssetCategory>().ToList(), c => c.ToString())));
                    break;
                case "3":
                    return;
            }
        }
    }

    private static async Task ManageAsync(string title, ILookupService service, Func<string, Task> add)
    {
        while (true)
        {
            Console.Clear();
            var items = await service.GetAllAsync();

            Console.WriteLine($"{title}\n{"ID",-5}{"Name",-22}{"Assets",-8}");
            foreach (var i in items)
                Console.WriteLine($"{i.Id,-5}{i.Name,-22}{i.AssetCount,-8}{i.Info}");

            Console.WriteLine("\n1. Add\n2. Rename\n3. Delete\n4. Back");
            var choice = Console.ReadLine();
            if (choice == "4") return;
            if (choice is not ("1" or "2" or "3")) continue;

            LookupItem? item = null;
            if (choice != "1")
            {
                var id = Input.Number("ID");
                item = items.FirstOrDefault(i => i.Id == id);
                if (item is null) { Pause("Not found."); continue; }
            }

            if (choice == "3")
            {
                if (item!.AssetCount > 0) Pause("In use, can't delete.");
                else await service.DeleteAsync(item.Id);
                continue;
            }

            var name = Input.Text("Name");
            if (name.Length > 20) Pause("Max 20 characters.");
            else if (await service.NameExistsAsync(name, item?.Id ?? 0)) Pause("Name already exists.");
            else if (item is null) await add(name);
            else await service.RenameAsync(item.Id, name);
        }
    }

    private static void Pause(string message)
    {
        Console.WriteLine($"{message} Press any key.");
        Console.ReadKey(true);
    }
}