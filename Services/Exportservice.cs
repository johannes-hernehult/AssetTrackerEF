using System.Globalization;
using System.Text.Json;

namespace AssetTrackerEF.Services;

public static class ExportService
{
    public static string Save<T>(List<T> rows, string name, string extension)
    {
        var props = typeof(T).GetProperties();
        var table = rows
            .Select(r => props.Select(p => Convert.ToString(p.GetValue(r), CultureInfo.InvariantCulture) ?? "").ToArray())
            .Prepend(props.Select(p => p.Name).ToArray())
            .ToList();

        var widths = props.Select((_, i) => table.Max(row => row[i].Length) + 2).ToArray();

        var content = extension switch
        {
            "json" => JsonSerializer.Serialize(rows, new JsonSerializerOptions { WriteIndented = true }),
            "csv" => string.Join(Environment.NewLine,
                table.Select(row => string.Join(",", row.Select(Escape)))),
            _ => string.Join(Environment.NewLine,
                table.Select(row => string.Concat(row.Select((v, i) => v.PadRight(widths[i])))))
        };

        Directory.CreateDirectory("exports");
        var path = Path.Combine("exports", $"{name}-{DateTime.Now:yyyyMMdd-HHmmss}.{extension}");
        File.WriteAllText(path, content);
        return Path.GetFullPath(path);
    }

    private static string Escape(string value) =>
        value.IndexOfAny([',', '"', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}