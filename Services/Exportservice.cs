using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AssetTrackerEF.Services;

public static class ExportService
{
    public static string Save<T>(List<T> rows, string name, string extension)
    {
        // Reflection lets one export method handle any record/row type.
        var props = typeof(T).GetProperties();
        var table = rows
            .Select(r => props.Select(p => Convert.ToString(p.GetValue(r), CultureInfo.InvariantCulture) ?? "").ToArray())
            .Prepend(props.Select(p => p.Name).ToArray())
            .ToList();

        // TXT columns are padded to the widest value in each column.
        var widths = props.Select((_, i) => table.Max(row => row[i].Length) + 2).ToArray();

        // TXT is the default format for any extension other than JSON or CSV.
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
        // Excel needs the UTF-8 BOM to read non-ASCII characters in CSV files.
        File.WriteAllText(path, content, new UTF8Encoding(extension == "csv"));
        return Path.GetFullPath(path);
    }

    private static string Escape(string value) =>
        // Quote CSV fields containing commas, quotes, or newlines.
        value.IndexOfAny([',', '"', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}