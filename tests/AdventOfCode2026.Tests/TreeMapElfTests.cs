using AdventOfCode2026.Elves;

namespace AdventOfCode2026.Tests;

public class TreeMapElfTests
{
    [Fact]
    public void Greet_ReturnsExpectedGreeting()
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        List<string> treeRows = fileReaderElf.ReadFileAsStrings("TestData/Day03Test01.txt");
        TreeMapElf treeMapElf = new TreeMapElf(treeRows);
        int expectedSquareCount = 1;
        int actualSquareCount;

        // Act
        actualSquareCount = treeMapElf.CountSquares();

        // Assert
        Assert.Equal(expectedSquareCount, actualSquareCount);
    }
}
