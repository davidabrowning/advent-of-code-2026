using AdventOfCode2026.Objects;

namespace AdventOfCode2026.Elves;

public class Day03RunnerElf
{

    public void Go()
    {
        FileReaderElf fileReaderElf = new FileReaderElf();
        TreeMap treeMap = new TreeMap(fileReaderElf.ReadFileAsStrings("InputData/Day03.txt"));

        int squareCount = treeMap.CountSquares();
        Console.WriteLine(squareCount);

        int rotatedSquareCount = treeMap.CountRotatedSquares();
        Console.WriteLine(rotatedSquareCount);
    }
}