namespace AdventOfCode._2023;

public class Day3Part2 : IDayPart
{
    public int Query(string[] lines)
    {
        char[][] chars;
        Dictionary<(int, int), List<int>> astPowers = new Dictionary<(int, int), List<int>>();

        chars = lines.Select(l=>l.ToCharArray()).ToArray();
        chars = chars.Select(a => a.Where(aa=>aa != '\r').ToArray()).ToArray();
        for(int row = 0; row < chars.Count(); row++)
        {
            for(int charIndex = 0; charIndex < chars[0].Length; charIndex++)
            {
                if (char.IsDigit(chars[row][charIndex]))
                {
                    List<char> li = new List<char>();
                    int numberEnd = charIndex;
                    do
                    {
                        li.Add(chars[row][numberEnd]);
                        numberEnd++;
                    }
                    while (numberEnd < chars[0].Length && char.IsDigit(chars[row][numberEnd]));
                    List<(int, int)> asts = This(chars, charIndex, numberEnd - 1, row);
                    foreach(var tuple in asts)
                    {
                        if (astPowers.ContainsKey(tuple)) astPowers[tuple].Add(int.Parse(string.Join("", li)));
                        else astPowers.Add(tuple, new List<int>() { int.Parse(string.Join("", li))});
                    }
    /*                if (){
                        var ans =);
                        Console.WriteLine(ans);
                        sum += ans;
                    }*/
                    charIndex = numberEnd;
                }
            }
        }
        return astPowers.Where(kv => kv.Value.Count == 2).Select(kv => kv.Value.Aggregate(1, (a, b) => a * b)).Sum();
    }

    private List<(int,int)> This(char[][] table, int start, int end, int row)
    {
        List<(int, int)> res = new List<(int, int)>();
        int colMax = table.Count(); int rowMax = table[0].Length;
        List<(int, int)> coords = new List<(int, int)>
        {
            (row,start-1),
            (row,end+1),
            (row-1,start-1),
            (row+1,start-1),
            (row-1,end+1),
            (row+1,end+1),
        };
        for (int s = start; s <= end; s++)
        {
            coords.Add((row - 1, s));
            coords.Add((row + 1, s));
        }
        foreach((int r,int c) c in coords)
        {
            if (c.c < 0 || c.r < 0 || c.r >= rowMax || c.c >= colMax)
                continue;
            if (What(table[c.r][c.c]))
            {
                res.Add((c.r, c.c));
            }
        }
        return res;
    }

    private bool What(char c)
    {
        return c == '*';//!char.IsDigit(c) && c != '.';
    }       
}
