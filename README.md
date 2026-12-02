# Advent of Code 2026

My solutions for [Advent of Code 2026](https://adventofcode.com/2026), written in C# (.NET).

## Project Structure

```text
AdventOfCode2026/
├── Program.cs          # Auto-discovers and runs daily solutions with timing
├── IDay.cs             # Common interface implemented by each day
├── InputHelper.cs      # Helper for reading puzzle and example inputs
├── Days/               # Daily puzzle implementations (Day01.cs, Day02.cs, ...)
├── Examples/           # Sample inputs from puzzle descriptions (Day01.txt, ...)
└── Inputs/             # Personal puzzle inputs (git-ignored)
```

## Prerequisites
- .NET 9.0 SDK (or newer)

## Running the solution
Run the latest implemented day (both example and real inputs):
```
dotnet run -c Release
```
Run only the example input for the latest day:
```
dotnet run -- --example
```
Run a specific day (e.g., Day 1):
```
dotnet run -c Release -- 1
dotnet run -- 1 --example
```

## Adding a New Day

- Create Days/DayXX.cs implementing IDay (with DayNumber => X).

- Add the sample input to Examples/DayXX.txt.

- Add your puzzle input to Inputs/DayXX.txt.

- Run dotnet run — the runner automatically discovers the highest DayNumber via reflection.

- Note: Per Advent of Code guidelines, personal puzzle inputs in Inputs/ are excluded from version control via .gitignore.