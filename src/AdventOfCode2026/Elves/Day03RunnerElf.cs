namespace AdventOfCode2026.Elves;

public class Day03RunnerElf
{

    public void Go()
    {
        FileReaderElf fileReaderElf = new FileReaderElf();
        TreeMapElf treeMapElf = new TreeMapElf(fileReaderElf.ReadFileAsStrings("InputData/Day03.txt"));

        int squareCount = treeMapElf.CountSquares();
        Console.WriteLine(squareCount);

        int rotatedSquareCount = treeMapElf.CountRotatedSquares();
        Console.WriteLine(rotatedSquareCount);
    }
}