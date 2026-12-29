using AdventOfCode2026.Elves;

namespace AdventOfCode2026.Tests;

public class TreeMapElfTests
{
    [Fact]
    public void Greet_ReturnsExpectedGreeting()
    {
        // Arrange
        List<string> rows = new List<string> { "#...#", ".....", ".....", ".....", "#...#" };
        TreeMapElf treeMapElf = new TreeMapElf(rows);
        int expectedSquareCount = 1;
        int actualSquareCount;

        // Act
        actualSquareCount = treeMapElf.CountSquares();

        // Assert
        Assert.Equal(expectedSquareCount, actualSquareCount);
    }
}
