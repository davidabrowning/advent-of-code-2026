using AdventOfCode2026.Elves;
using AdventOfCode2026.Objects;

namespace AdventOfCode2026.Tests;

public class ShippingContainerTests
{
    [Fact]
    public void TotalMininumInstructions_ReturnsExpectedCount()
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        List<Barcode> barcodes = new List<Barcode>();
        List<string> barcodeStrings = fileReaderElf.ReadFileAsStrings("TestData/Day04/Test01.txt");
        foreach (string barcodeString in barcodeStrings)
            barcodes.Add(new Barcode(barcodeString));
        ShippingContainer container = new ShippingContainer(barcodes);
        int expectedCount = 16;
        int actualCount;

        // Act
        actualCount = container.TotalMinimumInstructions;

        // Assert
        Assert.Equal(expectedCount, actualCount);
    }

    [Fact]
    public void SingleInstructions_ReturnsExpectedCount()
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        List<Barcode> barcodes = new List<Barcode>();
        List<string> barcodeStrings = fileReaderElf.ReadFileAsStrings("TestData/Day04/Test02.txt");
        foreach (string barcodeString in barcodeStrings)
            barcodes.Add(new Barcode(barcodeString));
        ShippingContainer container = new ShippingContainer(barcodes);
        int expectedCount = 16;
        int actualCount;

        // Act
        actualCount = container.SingleInstructions;

        // Assert
        Assert.Equal(expectedCount, actualCount);
    }
}
