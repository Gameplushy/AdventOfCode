using AdventOfCode;
using AdventOfCode._2026;

string[] lines = await File.ReadAllLinesAsync("input.txt");

IDayPart day = new Day3Part1();

Console.WriteLine(day.Query(lines));