using System;

namespace AdventOfCode._2026;

public class Day1Part1 : IDayPart
{
    public int Query(string[] lines)
    {
        return lines.GroupBy(l => int.Parse(l)).OrderByDescending(g => g.Count()).Take(3).Select(g => g.Key).Aggregate(1, (current, next) => current*=next);
    }
}
