using System.Globalization;

namespace AssetTrackerEF.Helpers;

public static class Input
{
    public static string Text(string prompt)
    {
        while (true)
        {
            var value = Optional(prompt);
            if (value is not null) return value;
            Console.WriteLine("This field is required.");
        }
    }

    public static string? Optional(string prompt)
    {
        Console.Write($"{prompt} (q = cancel): ");
        var line = Console.ReadLine();
        // null means input has ended. q is a control input, not a normal field value.
        if (line is null || string.Equals(line.Trim(), "q", StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();
        var value = line.Trim();
        return value.Length == 0 ? null : value;
    }

    // Only digits and a decimal point, so "999,50" is rejected instead of read as 99950.
    private static bool TryPrice(string text, out decimal value) =>
        decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
        && value >= 0.01m && value <= 1_000_000;

    public static decimal Price(string prompt)
    {
        while (true)
        {
            if (TryPrice(Text(prompt), out var value)) return value;
            Console.WriteLine("Enter a price from 0.01 to 1000000, e.g. 999.50");
        }
    }

    public static DateOnly Date(string prompt)
    {
        while (true)
        {
            if (DateOnly.TryParseExact(Text($"{prompt} (yyyy-MM-dd)"), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) return date;
            Console.WriteLine("Invalid date.");
        }
    }

    public static T Choose<T>(string title, List<T> items, Func<T, string> label)
    {
        Console.WriteLine($"\n{title}:");
        for (var i = 0; i < items.Count; i++)
            Console.WriteLine($"{i + 1}. {label(items[i])}");

        while (true)
        {
            if (int.TryParse(Text("Number"), out var n) && n >= 1 && n <= items.Count)
                return items[n - 1];
            Console.WriteLine("Invalid choice.");
        }
    }

    public static int Number(string prompt)
    {
        while (true)
        {
            if (int.TryParse(Text(prompt), out var n)) return n;
            Console.WriteLine("Enter a whole number.");
        }
    }

    public static string Keep(string prompt, string current) =>
        Optional($"{prompt} [{current}]") ?? current;

    public static decimal Keep(string prompt, decimal current)
    {
        while (true)
        {
            var text = Optional($"{prompt} [{current.ToString("0.##", CultureInfo.InvariantCulture)}]");
            if (text is null) return current;
            if (TryPrice(text, out var value)) return value;
            Console.WriteLine("Invalid price. Use . for decimals, e.g. 999.50");
        }
    }

    public static DateOnly Keep(string prompt, DateOnly current)
    {
        while (true)
        {
            var text = Optional($"{prompt} [{current:yyyy-MM-dd}]");
            if (text is null) return current;
            if (DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date)) return date;
            Console.WriteLine("Invalid date.");
        }
    }

    public static T Keep<T>(string title, List<T> items, T current, Func<T, string> label)
    {
        Console.WriteLine($"\n{title} [{label(current)}]:");
        for (var i = 0; i < items.Count; i++)
            Console.WriteLine($"{i + 1}. {label(items[i])}");

        while (true)
        {
            var text = Optional("Number");
            // Blank input keeps the current selection.
            if (text is null) return current;
            if (int.TryParse(text, out var n) && n >= 1 && n <= items.Count) return items[n - 1];
            Console.WriteLine("Invalid choice.");
        }
    }
}