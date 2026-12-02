namespace AdventOfCode2026.Days;

public class Day02 : IDay
{
    public int DayNumber => 2;

    public object Part1(string input)
    {
        long counter = 0;
        string map = "roygbv";
        int pos = 0;
        foreach (char c in input)
        {
            pos = Step(pos, map);
            char current = map[pos];
            counter++;
            while (map[pos] != c)
            {
                pos = Step(pos, map);
                counter++;
            }
        }
        
        return counter;
    }

    public object Part2(string input)
    {
        string map = "roygbv";
        
        return 0;
    }

    int Step(int pos, string map)
    {
        pos++;
        if (pos >= map.Length)
        {
            pos = 0;
        }
        return pos;
    }
}