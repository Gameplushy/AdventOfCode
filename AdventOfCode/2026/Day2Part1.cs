using System;

namespace AdventOfCode._2026;

public class Day2Part1 : IDayPart
{
    public int Query(string[] lines)
    {
        string line = lines.Single();
        string rainbow = "roygbvroygbv";
        int distance = 0;
        line.Aggregate('r',(prev, current) =>
        {
            int val = rainbow.Substring(rainbow.IndexOf(prev) +1).IndexOf(current) +1;
            distance+=val;
            return current;
        });
        return distance;
    }
}
