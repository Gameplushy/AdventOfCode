using AdventOfCode;
using AdventOfCode._2026;

string[] lines = await File.ReadAllLinesAsync("input.txt");

IDayPart day = new Day2Part2();

Console.WriteLine(day.Query(lines));