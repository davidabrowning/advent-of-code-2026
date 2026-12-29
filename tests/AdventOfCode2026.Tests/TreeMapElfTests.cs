using AdventOfCode2026.Elves;

namespace AdventOfCode2026.Tests;

public class TreeMapElfTests
{
    [Theory]
    [InlineData("01", 1)]
    public void CountSquares_ReturnsExpectedCount(string testNum, int expectedSquareCount)
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        List<string> treeRows = fileReaderElf.ReadFileAsStrings($"TestData/Day03Test{testNum}.txt");
        TreeMapElf treeMapElf = new TreeMapElf(treeRows);
        int actualSquareCount;

        // Act
        actualSquareCount = treeMapElf.CountSquares();

        // Assert
        Assert.Equal(expectedSquareCount, actualSquareCount);
    }
}
