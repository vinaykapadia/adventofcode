namespace AdventOfCode._2026.Day02;

[ProblemName("Fulminating Farmland")]      
internal class Solution : ISolver
{
    public object PartOne(string input)
    {
        var road = new[] {'r', 'o', 'y', 'g', 'b', 'v'};
        var pos = 0;

        foreach (var c in input)
        {
            pos++;
            while (c != road[pos % road.Length])
            {
                pos++;
            }
        }

        return pos;
    }

    public object PartTwo(string input)
    {
        return 0;
    }
}
