namespace AdventOfCode._2023;

public class Day4Part2 : IDayPart
{
    public int Query(string[] lines)
    {
        int sum = 0;
        Dictionary<int, int> bonusTickets = new Dictionary<int, int>();
        
        foreach(string line in lines)
        {
            var gNumber = int.Parse(line.Split(":")[0].Split(" ").Last());
            var ticketCount = 1 +  (bonusTickets.ContainsKey(gNumber) ? bonusTickets[gNumber] : 0);
            var winningNumbers = line.Split("|")[0].Split(":").Last().Split(" ").Where(i=>i!="").Select(n=>int.Parse(n));
            var myNumbers = line.Split("|").Last().Split(" ").Where(i=>i!="").Select(n=>int.Parse(n));

            var winnerCount = myNumbers.Where(n => winningNumbers.Contains(n)).Count();
            for(int i = 1; i<=winnerCount; i++)
            {
                if (bonusTickets.ContainsKey(gNumber + i)) bonusTickets[gNumber + i] += ticketCount;
                else bonusTickets.Add(gNumber + i, ticketCount);
            }
            sum += ticketCount;
    /*        var n = 0;
            for (int i = 1; i <= winners.Count(); i++)
            {
                if (i == 1) n = 1;
                else n *= 2;
            }*/
            //sum += n;
        }
        return sum;
    }     
}
