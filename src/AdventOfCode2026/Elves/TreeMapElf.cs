namespace AdventOfCode2026.Elves;

public class TreeMapElf
{
    public List<string> TreeRows { get; set; } = new List<string>();
    public int Width { get { return TreeRows[0].Length; } }
    public int Height { get { return TreeRows.Count; } }

    public TreeMapElf(List<string> treeRows)
    {
        TreeRows = treeRows;
    }

    public int CountSquares()
    {
        int squareCount = 0;

        for (int firstTreeRow = 0; firstTreeRow < Height - 1; firstTreeRow++)
        {
            for (int firstTreeX = 0; firstTreeX < Width - 1; firstTreeX++)
            {
                if (TreeRows[firstTreeRow][firstTreeX] == '.')
                    continue;

                for (int secondTreeX = firstTreeX+1; secondTreeX < Width; secondTreeX++)
                {
                    if (TreeRows[firstTreeRow][secondTreeX] == '.')
                        continue;

                    int thirdTreeRow = firstTreeRow + (secondTreeX - firstTreeX);

                    if (thirdTreeRow >= Height)
                        continue;

                    if (TreeRows[thirdTreeRow][firstTreeX] == '#' && TreeRows[thirdTreeRow][secondTreeX] == '#')
                        squareCount++;
                }                
            }
        }

        return squareCount;
    }
}