using System.Diagnostics;
using System.Reflection;
using AdventOfCode2026;

var days = Assembly.GetExecutingAssembly()
    .GetTypes()
    .Where(t => typeof(IDay).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
    .Select(t => (IDay)Activator.CreateInstance(t)!)
    .OrderBy(d => d.DayNumber)
    .ToList();

if (days.Count == 0)
{
    Console.WriteLine("No days implemented yet.");
    return;
}

var exampleOnly = args.Contains("--example") || args.Contains("-e");
var dayArg = args.FirstOrDefault(a => int.TryParse(a, out _));

var targetDay = dayArg is not null
    ? days.First(d => d.DayNumber == int.Parse(dayArg))
    : days.Last();

Console.WriteLine($"=== Day {targetDay.DayNumber:D2} ===");

RunPart("Example Part 1", () => targetDay.Part1(InputHelper.ReadExample(targetDay.DayNumber)));
RunPart("Example Part 2", () => targetDay.Part2(InputHelper.ReadExample(targetDay.DayNumber)));

if (!exampleOnly)
{
    Console.WriteLine();
    RunPart("Real Part 1   ", () => targetDay.Part1(InputHelper.ReadInput(targetDay.DayNumber)));
    RunPart("Real Part 2   ", () => targetDay.Part2(InputHelper.ReadInput(targetDay.DayNumber)));
}

static void RunPart(string label, Func<object> solver)
{
    var sw = Stopwatch.StartNew();
    var result = solver();
    sw.Stop();
    Console.WriteLine($"{label}: {result} ({sw.Elapsed.TotalMilliseconds:F2} ms)");
}