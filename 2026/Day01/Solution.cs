namespace AdventOfCode._2026.Day01;

[ProblemName("Dusty Shed")]      
internal class Solution : ISolver
{

    public object PartOne(string input)
    {
        var lines = input.Lines();
        var counts = new AutoAddingDictionary<string, int>();

        foreach(var line in lines)
        {
            counts[line]++;
        }

        PartBAnswer = counts.OrderBy(x => x.Value).Take(3).Aggregate(1, (current, item) => current * int.Parse(item.Key));

        return counts.OrderByDescending(x => x.Value).Take(3).Aggregate(1, (current, item) => current * int.Parse(item.Key));
    }

    public object PartTwo(string input)
    {
        return PartBAnswer;
    }
}
