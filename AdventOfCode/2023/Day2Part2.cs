namespace AdventOfCode._2023;

public class Day2Part2 : IDayPart
{
    public int Query(string[] lines)
    {
        int sum = 0;

        foreach(string line in lines)
        {
            var game = line.Split(";"); game[0] = game[0].Split(":").Last();
            int maxRed = 0, maxBlue = 0, maxGreen = 0;
            foreach(var draw in game)
            {
                var d = draw.Split(",").Select(a=>a.Trim());
                foreach(var blocks in d)
                {
                    var intAndColor = blocks.Split(" ");
                    switch (intAndColor.Last())
                    {
                        case "red":
                            maxRed = Math.Max(maxRed,int.Parse(intAndColor.First()));
                            break;
                        case "green":
                            maxGreen = Math.Max(maxGreen, int.Parse(intAndColor.First()));
                            break;
                        case "blue":
                            maxBlue = Math.Max(maxBlue, int.Parse(intAndColor.First()));
                            break;
                    }
                }
            }
            sum += maxRed * maxGreen * maxBlue;        
        }
        return sum;
    }
}
