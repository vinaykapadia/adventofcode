namespace AdventOfCode._2024.Day05;

[ProblemName("Print Queue")]      
internal class Solution : ISolver
{

    public object PartOne(string input)
    {
	    var lines = input.Lines();
	    int i;
	    var rules = new AutoAddingDictionary<int, List<int>>();

	    for (i = 0; lines[i].Contains('|'); i++)
	    {
		    var nums = lines[i].Split('|');
			rules[int.Parse(nums[0])].Add(int.Parse(nums[1]));
	    }

	    return rules.Count;
    }

    public object PartTwo(string input)
    {
        return 0;
    }
}
