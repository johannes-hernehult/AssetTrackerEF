using AssetTrackerEF.Models.Assets;

namespace AssetTrackerEF.Data;

public static class SeedData
{
    public static List<Asset> Assets()
    {
        // (model, brandId, typeId, price)
        (string Model, int Brand, int Type, decimal Price)[] items =
        [
            ("ThinkPad X1", 1, 1, 1500), ("ThinkCentre M90", 1, 2, 1100),
            ("ThinkPhone", 1, 3, 700),   ("Tab P12", 1, 4, 400),
            ("MacBook Pro", 2, 1, 2000), ("iMac", 2, 2, 1500),
            ("iPhone 15", 2, 3, 900),    ("iPad Air", 2, 4, 650),
            ("ZenBook 14", 3, 1, 1100),  ("ROG Station", 3, 2, 2200),
            ("Zenfone 10", 3, 3, 700),   ("ZenPad", 3, 4, 300),
            ("Galaxy Book4", 4, 1, 1200), ("Galaxy AIO", 4, 2, 1000),
            ("Galaxy S24", 4, 3, 850),   ("Galaxy Tab S9", 4, 4, 800)
        ];

        // Today these give Red, Yellow, Normal, Normal
        DateOnly[] dates = [new(2024, 2, 15), new(2024, 5, 10), new(2025, 3, 1), new(2026, 2, 1)];

        var assets = new List<Asset>();
        var id = 1;

        foreach (var item in items)
        {
            var serial = $"SN-{id:000}";
            var date = dates[(item.Brand + 2 * item.Type) % 4];
            var warranty = date.AddYears(2);
            var office = (item.Brand + item.Type) % 4 + 1;

            Asset asset = item.Type <= 2
                ? new ComputerAsset(item.Model, serial, date, item.Price, warranty, item.Brand, item.Type, office)
                : new MobileAsset(item.Model, serial, date, item.Price, warranty, item.Brand, item.Type, office);

            asset.Id = id++;
            assets.Add(asset);
        }

        return assets;
    }
}