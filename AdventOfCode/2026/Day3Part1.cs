using System;

namespace AdventOfCode._2026;

public class Day3Part1 : IDayPart
{
    public int Query(string[] lines)
    {
        int squares = 0;
        int dimension = lines.Count();
        for(int i = 0; i < dimension; i++)
        {
            for(int j = 0; j < dimension; j++)
            {
                int size = 1;
                while(i+size < dimension && j+size < dimension)
                {
                    if(lines[i][j]=='#'
                    && lines[i+size][j+size]=='#'
                    && lines[i+size][j]=='#'
                    && lines[i][j+size]=='#')
                        squares++;
                    size++;
                }
            }
        }
        return squares;
    }
}
