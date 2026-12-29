using AssetTrackerEF.Models;
using AssetTrackerEF.Models.Assets;
using AssetTrackerEF.Services;

namespace AssetTrackerEF.Reports;

public record OfficeSummary(Office Office, int Count, decimal TotalUsd);

public static class AssetReports
{
    public static List<OfficeSummary> PerOffice(List<Office> offices, List<Asset> assets) =>
        offices.Select(o =>
        {
            // Filter per office because the report needs count and USD total together.
            var own = assets.Where(a => a.OfficeId == o.Id).ToList();
            return new OfficeSummary(o, own.Count, own.Sum(a => a.PriceUsd));
        }).ToList();

    public static List<Asset> NearExpiry(List<Asset> assets) =>
        // Non-normal status means less than six months remain or the lifecycle has expired.
        assets.Where(a => AssetStatusCalculator.Get(a.PurchaseDate) != AssetStatus.Normal)
            .OrderBy(a => a.PurchaseDate).ToList();

    public static List<Asset> MostExpensive(List<Asset> assets, int count = 5) =>
        assets.OrderByDescending(a => a.PriceUsd).Take(count).ToList();
}