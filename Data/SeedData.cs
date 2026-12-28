using AssetTrackerEF.Models.Assets;

namespace AssetTrackerEF.Data;

public static class SeedData
{
    public static List<Asset> Assets()
    {
        // Today these give Red, Yellow, Normal, Normal
        DateOnly[] dates = [new(2024, 2, 15), new(2024, 5, 10), new(2025, 3, 1), new(2026, 2, 1)];

        // TypeId: 1-2 computer, 3-4 mobile, 5-7 office
        (string Model, int Brand, int Type, decimal Price)[] items =
        [
            ("ThinkPad X1", 1, 1, 1500), ("ThinkCentre M90", 1, 2, 1100),
            ("ThinkPhone", 1, 3, 700), ("Tab P12", 1, 4, 400),
            ("MacBook Pro", 2, 1, 2000), ("iMac", 2, 2, 1500),
            ("iPhone 15", 2, 3, 900), ("iPad Air", 2, 4, 650),
            ("ZenBook 14", 3, 1, 1100), ("ROG Station", 3, 2, 2200),
            ("Zenfone 10", 3, 3, 700), ("ZenPad", 3, 4, 300),
            ("Galaxy Book4", 4, 1, 1200), ("Galaxy AIO", 4, 2, 1000),
            ("Galaxy S24", 4, 3, 850), ("Galaxy Tab S9", 4, 4, 800),
            ("LaserJet Pro", 5, 5, 350), ("OfficeJet 9010", 5, 5, 250),
            ("Xpress M2070", 4, 5, 200), ("Color LaserJet", 5, 5, 500),
            ("ThinkVision T27", 1, 6, 300), ("ProArt PA278", 3, 6, 400),
            ("ViewFinity S8", 4, 6, 450), ("E24 G5", 5, 6, 200),
            ("ThinkSmart Hub", 1, 7, 900), ("Apple TV 4K", 2, 7, 150),
            ("RT-AX88U Router", 3, 7, 250), ("ScanJet Pro", 5, 7, 400)
        ];

        var assets = new List<Asset>();

        for (var i = 0; i < items.Length; i++)
        {
            var (model, brand, type, price) = items[i];
            var serial = $"SN-{i + 1:000}";
            var date = dates[(2 * i + i / 4) % 4];
            var warranty = date.AddYears(2);
            var office = (i + i / 4) % 4 + 1;

            Asset asset = type switch
            {
                <= 2 => new ComputerAsset(model, serial, date, price, warranty, brand, type, office),
                <= 4 => new MobileAsset(model, serial, date, price, warranty, brand, type, office),
                _ => new OfficeAsset(model, serial, date, price, warranty, brand, type, office)
            };

            asset.Id = i + 1;
            assets.Add(asset);
        }

        return assets;
    }
}