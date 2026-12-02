namespace AdventOfCode2026;

public interface IDay
{
    int DayNumber { get; }
    object Part1(string input);
    object Part2(string input);
}