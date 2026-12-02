namespace AdventOfCode2026.Days;

public class Day01 : IDay
{
    public int DayNumber => 1;

    public object Part1(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Dictionary<int, int> numbers = new Dictionary<int, int>();
        foreach (string l in lines)
        {
            if (!numbers.ContainsKey(int.Parse(l)))
            {
                numbers.Add(int.Parse(l), 1);
            }
            else
            {
                numbers[int.Parse(l)]++;
            }
        }

        var sortedNumbers = numbers.OrderBy(x => x.Value);
        var lastThree = sortedNumbers.TakeLast(3);
        lastThree = lastThree.OrderByDescending(x => x.Key);
        long sum = 0;
        foreach (KeyValuePair<int, int> pair in lastThree)
        {
            if (sum == 0)
            {
                sum = pair.Key;
            }
            else
            {
                sum *= pair.Key;
            }
        }

        return sum;
    }

    public object Part2(string input)
    {
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Dictionary<int, int> numbers = new Dictionary<int, int>();
        foreach (string l in lines)
        {
            if (!numbers.ContainsKey(int.Parse(l)))
            {
                numbers.Add(int.Parse(l), 1);
            }
            else
            {
                numbers[int.Parse(l)]++;
            }
        }

        var sortedNumbers = numbers.OrderBy(x => x.Value);
        var firstThree = sortedNumbers.Take(3);
        firstThree = firstThree.OrderByDescending(x => x.Key);
        long sum = 0;
        foreach (KeyValuePair<int, int> pair in firstThree)
        {
            if (sum == 0)
            {
                sum = pair.Key;
            }
            else
            {
                sum *= pair.Key;
            }
        }

        return sum;
    }
}