using AdventOfCode2026.Objects;

namespace AdventOfCode2026.Tests;

public class BarcodeTests
{
    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    [InlineData("??bg?v??", 4)]
    [InlineData("??b?????", 1)]
    [InlineData("???", 1)]
    [InlineData("rgbdar", 5)]
    public void MininumInstructions_ReturnsExpectedCount(string input, int expectedCount)
    {
        // Arrange
        Barcode barcode = new Barcode(input);
        int actualCount;

        // Act
        actualCount = barcode.MinimumInstructions;

        // Assert
        Assert.Equal(expectedCount, actualCount);
    }
}
