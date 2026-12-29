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

    public int CountRotatedSquares()
    {
        int squareCount = 0;

        for (int firstTreeRow = 0; firstTreeRow < Height - 1; firstTreeRow++)
        {
            for (int firstTreeX = 0; firstTreeX < Width - 1; firstTreeX++)
            {
                if (TreeRows[firstTreeRow][firstTreeX] == '.')
                    continue;

                for (int secondTreeRow = firstTreeRow; secondTreeRow < Height; secondTreeRow++)
                {
                    for (int secondTreeX = firstTreeX+1; secondTreeX < Width; secondTreeX++)
                    {
                        if (TreeRows[secondTreeRow][secondTreeX] == '.')
                            continue;

                        int thirdTreeRow = firstTreeRow + (secondTreeX - firstTreeX);
                        int thirdTreeX = firstTreeX - (secondTreeRow - firstTreeRow);
                        int fourthTreeRow = secondTreeRow + (secondTreeX - firstTreeX);
                        int fourthTreeX = secondTreeX - (secondTreeRow - firstTreeRow);

                        if (thirdTreeRow < 0 || thirdTreeRow >= Height)
                            continue;
                        if (fourthTreeRow < 0 || fourthTreeRow >= Height)
                            continue;
                        if (thirdTreeX < 0 || thirdTreeX >= Width)
                            continue;
                        if (fourthTreeX < 0 || fourthTreeX >= Width)
                            continue;
                            
                        if (TreeRows[thirdTreeRow][thirdTreeX] == '#' && TreeRows[fourthTreeRow][fourthTreeX] == '#')
                            squareCount++;
                    }
                }
                
            }
        }

        return squareCount;
    }
}