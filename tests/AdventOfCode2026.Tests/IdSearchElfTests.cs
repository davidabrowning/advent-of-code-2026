using AdventOfCode2026.Elves;

namespace AdventOfCode2026.Tests;

public class IdSearchElfTests
{
    [Fact]
    public void FindThreeMostCommonIds_ReturnsExpectedIds()
    {
        // Arrange
        IdSearchElf idSearchElf = new IdSearchElf();
        List<int> input = new List<int> { 1, 2, 3, 4, 5, 6, 4, 5, 5, 1 };
        List<int> expectedIds = new List<int> { 1, 4, 5 };
        List<int> actualIds;

        // Act
        actualIds = idSearchElf.FindThreeMostCommonIds(input);

        // Assert
        Assert.Contains(expectedIds[0], actualIds);
        Assert.Contains(expectedIds[1], actualIds);
        Assert.Contains(expectedIds[2], actualIds);
    }
}
