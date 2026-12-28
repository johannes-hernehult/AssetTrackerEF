namespace AssetTrackerEF.Services;

public enum AssetStatus { Normal, Yellow, Red }

public static class AssetStatusCalculator
{
    public static AssetStatus Get(DateOnly purchased)
    {
        var end = purchased.AddYears(3);
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (end < today.AddMonths(3)) return AssetStatus.Red;
        if (end < today.AddMonths(6)) return AssetStatus.Yellow;
        return AssetStatus.Normal;
    }
}