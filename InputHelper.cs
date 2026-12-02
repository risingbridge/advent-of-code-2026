namespace AdventOfCode2026;

public static class InputHelper
{
    public static string ReadInput(int day) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Inputs", $"Day{day:D2}.txt"));

    public static string ReadExample(int day) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Examples", $"Day{day:D2}.txt"));
}