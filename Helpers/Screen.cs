namespace AssetTrackerEF.Helpers;
using AssetTrackerEF.Services;
public static class Screen
{
    // Menu returns the option number, 0 for back, or -1 for invalid input.
    public static int Menu(string back, params string[] options)
    {
        Console.WriteLine();
        for (var i = 0; i < options.Length; i++)
            Console.WriteLine($"{i + 1}. {options[i]}");

        Console.Write($"\nChoose 1-{options.Length} and press Enter (q = {back}): ");
        var input = Console.ReadLine()?.Trim().ToLower();

        if (input is null or "q") return 0; // null means input has ended.
        return int.TryParse(input, out var number) && number >= 1 && number <= options.Length
            ? number : -1;
    }

    public static void Pause(string message = "")
    {
        Console.Write($"\n{message} Press Enter to continue...");
        Console.ReadLine();
    }

    private const string Reset = "\u001b[0m"; // ANSI reset sequence for terminal colors.

    public static void Prompt(string text) =>
        Console.Write($"\u001b[38;5;245m{text}{Reset}");

    public static void Header(string text)
    {
        Console.WriteLine($"\u001b[1m{text}{Reset}");
        Console.WriteLine(new string('─', text.Length));
    }

    public static void Row(string text, int index, ConsoleColor? color = null)
    {
        var background = index % 2 == 1 ? "\u001b[48;5;236m" : ""; // Alternate row shading.
        // ANSI foreground codes provide status colors in supported terminals.
        var foreground = color switch
        {
            ConsoleColor.Red => "\u001b[91m",
            ConsoleColor.Yellow => "\u001b[93m",
            _ => ""
        };
        Console.WriteLine($"{background}{foreground}{text}{Reset}");
    }

    public static ConsoleColor? ColorFor(AssetStatus status) => status switch
    {
        AssetStatus.Red => ConsoleColor.Red,
        AssetStatus.Yellow => ConsoleColor.Yellow,
        _ => null
    };
}