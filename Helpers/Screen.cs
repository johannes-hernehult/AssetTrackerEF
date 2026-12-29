namespace AssetTrackerEF.Helpers;

public static class Screen
{
    // Returns the option number, 0 for back, -1 for invalid input
    public static int Menu(string back, params string[] options)
    {
        Console.WriteLine();
        for (var i = 0; i < options.Length; i++)
            Console.WriteLine($"{i + 1}. {options[i]}");

        Console.Write($"\nChoose 1-{options.Length} and press Enter (q = {back}): ");
        var input = Console.ReadLine()?.Trim().ToLower();

        if (input == "q") return 0;
        return int.TryParse(input, out var number) && number >= 1 && number <= options.Length
            ? number : -1;
    }

    public static void Pause(string message = "")
    {
        Console.Write($"\n{message} Press Enter to continue...");
        Console.ReadLine();
    }
}