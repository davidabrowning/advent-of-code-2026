namespace AdventOfCode2026.Elves;

public class IdSearchElf
{
    public List<int> FindThreeMostCommonIds(List<int> input)
    {
        List<int> mostCommonIds = new List<int>();
        IEnumerable<IGrouping<int, int>> grouped = input.GroupBy(x => x).OrderByDescending(g => g.Count()).Take(3);
        foreach (IGrouping<int, int> group in grouped)
        {
            mostCommonIds.Add(group.Key);
        }
        return mostCommonIds;
    }

        public List<int> FindThreeLeastCommonIds(List<int> input)
    {
        List<int> leastCommonIds = new List<int>();
        IEnumerable<IGrouping<int, int>> grouped = input.GroupBy(x => x).OrderBy(g => g.Count()).Take(3);
        foreach (IGrouping<int, int> group in grouped)
        {
            leastCommonIds.Add(group.Key);
        }
        return leastCommonIds;
    }
}