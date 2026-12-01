namespace AdventOfCode._2023;

public class Day2Part1 : IDayPart
{
    public int Query(string[] lines)
    {
        int sum = 0;

        foreach(string line in lines)
        {
            var game = line.Split(";"); game[0] = game[0].Split(":").Last();
            bool valid = true;
            foreach(var draw in game)
            {
                if (!valid) break;
                var d = draw.Split(",").Select(a=>a.Trim());
                foreach(var blocks in d)
                {
                    if (!valid) break;
                    var intAndColor = blocks.Split(" ");
                    switch (intAndColor.Last())
                    {
                        case "red":
                            valid = int.Parse(intAndColor.First()) <= 12;
                            break;
                        case "green":
                            valid = int.Parse(intAndColor.First()) <= 13;
                            break;
                        case "blue":
                            valid = int.Parse(intAndColor.First()) <= 14;
                            break;
                    }
                }
            }
            if (valid)
                sum += int.Parse(string.Join("",line.Split(" ")[1].SkipLast(1)));
        }
        return sum;
    }
}
