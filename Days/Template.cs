namespace AdventOfCode2026.Days;

public class Template : IDay
{
    public int DayNumber => 1;

    public object Part1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return lines.Length;
    }

    public object Part2(string input)
    {
        return 0;
    }
}