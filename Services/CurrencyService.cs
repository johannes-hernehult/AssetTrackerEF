using System.Globalization;

namespace AssetTrackerEF.Services;

public static class CurrencyService
{
    // Fixed sample rates: units of local currency per 1 USD.
    private static readonly Dictionary<string, (decimal Rate, string Symbol)> Currencies = new()
    {
        ["USD"] = (1m, "$"),
        ["SEK"] = (9.50m, "kr"),
        ["EUR"] = (0.86m, "€"),
        ["TRY"] = (42m, "₺")
    };

    public static decimal FromUsd(decimal usd, string code) => usd * Currencies[code].Rate;

    public static string Format(decimal amount, string code) =>
        $"{amount.ToString("N2", CultureInfo.InvariantCulture)} {Currencies[code].Symbol}";
}