using AdventOfCode2026.Elves;
using AdventOfCode2026.Objects;

namespace AdventOfCode2026.Tests;

public class TreeMapTests
{
    [Theory]
    [InlineData("01", 1)]
    [InlineData("02", 1)]
    [InlineData("03", 1)]
    [InlineData("04", 1)]
    [InlineData("05", 2)]
    [InlineData("06", 2)]
    [InlineData("07", 2)]
    [InlineData("08", 2)]
    [InlineData("09", 5)]
    [InlineData("10", 30)]
    public void CountSquares_ReturnsExpectedCount(string testNum, int expectedSquareCount)
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        List<string> treeRows = fileReaderElf.ReadFileAsStrings($"TestData/Day03/Part1/Test{testNum}.txt");
        TreeMap treeMap = new TreeMap(treeRows);
        int actualSquareCount;

        // Act
        actualSquareCount = treeMap.CountSquares();

        // Assert
        Assert.Equal(expectedSquareCount, actualSquareCount);
    }

    [Theory]
    [InlineData("01", 1)]
    [InlineData("02", 1)]
    [InlineData("03", 1)]
    [InlineData("04", 1)]
    [InlineData("05", 6)]
    [InlineData("06", 6)]
    [InlineData("07", 5)]
    [InlineData("08", 196)]
    public void CountRotatedSquares_ReturnsExpectedCount(string testNum, int expectedSquareCount)
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        List<string> treeRows = fileReaderElf.ReadFileAsStrings($"TestData/Day03/Part2/Test{testNum}.txt");
        TreeMap treeMap = new TreeMap(treeRows);
        int actualSquareCount;

        // Act
        actualSquareCount = treeMap.CountRotatedSquares();

        // Assert
        Assert.Equal(expectedSquareCount, actualSquareCount);
    }
}
