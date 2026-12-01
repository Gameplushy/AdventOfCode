namespace AdventOfCode._2023;

public class Day4Part1 : IDayPart
{
    public int Query(string[] lines)
    {
        int sum = 0;

        foreach(string line in lines)
        {
            var winningNumbers = line.Split("|")[0].Split(":").Last().Split(" ").Where(i=>i!="").Select(n=>int.Parse(n));
            var myNumbers = line.Split("|").Last().Split(" ").Where(i=>i!="").Select(n=>int.Parse(n));
            var winners = myNumbers.Where(n => winningNumbers.Contains(n));
            var n = 0;
            for (int i = 1; i <= winners.Count(); i++)
            {
                if (i == 1) n = 1;
                else n *= 2;
            }
            sum += n;
        }
        return sum;
    }     
}
