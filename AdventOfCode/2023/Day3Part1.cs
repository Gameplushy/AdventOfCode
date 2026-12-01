namespace AdventOfCode._2023;

public class Day3Part1 : IDayPart
{
    public int Query(string[] lines)
    {
        int sum = 0;
        char[][] chars;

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
                    if (This(chars, charIndex, numberEnd-1, row)){
                        var ans = int.Parse(string.Join("", li));
                        Console.WriteLine(ans);
                        sum += ans;
                    }
                    charIndex = numberEnd;
                }
            }
        }

        return sum;

        bool This(char[][] table, int start, int end, int row)
        {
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
                    return true;
            }
            return false;
        }

        bool What(char c)
        {
            return !char.IsDigit(c) && c != '.';
        }
    }
}
