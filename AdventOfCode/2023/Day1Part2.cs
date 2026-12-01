using System;
using System.Text.RegularExpressions;

namespace AdventOfCode._2023;

public class Day1Part2 : IDayPart
{
        List<(string, int)> numbers = new List<(string, int)>
    {
        ("zero",0),
        ("one",1),
        ("two",2),
        ("three",3),
        ("four",4),
        ("five",5),
        ("six",6),
        ("seven",7),
        ("eight",8),
        ("nine",9)
    };

    List<(string, string)> groups = new List<(string, string)>
    {
        ("zerone","zeroone"),
        ("oneight","oneeight"),
        ("twone","twoone"),
        ("threeight","threeeight"),
        ("fiveight","fiveeight"),
        ("sevenine","sevennine"),
        ("eighthree","eightthree"),
        ("eightwo","eighttwo"),
        ("nineight","nineeight")
    };

    public int Query(string[] lines)
    {
        int sum = 0;

        foreach(string readLine in lines)
        {
            string line = readLine;
            List<int> numberConga = new List<int>();
            string tape = "";
            foreach((string,string) a in groups)
            {
                line = Regex.Replace(line, a.Item1, a.Item2);
            }
            foreach(char c in line)
            {
                if (char.IsLetter(c))
                {
                    tape += c;
                    foreach ((string, int) n in numbers)
                    {
                        if (Regex.Match(tape, n.Item1).Success)
                        {
                            tape = "";
                            numberConga.Add(n.Item2);
                        }
                    }
                }
                else
                {
                    tape = "";
                    numberConga.Add(int.Parse(c.ToString()));
                }
            
            }
            Console.WriteLine(line+" -> "+string.Join("",numberConga) +$"({numberConga.First()}{numberConga.Last()})");
            sum += int.Parse(numberConga.First() + "" + numberConga.Last());
        }
        return sum;
    }
}
