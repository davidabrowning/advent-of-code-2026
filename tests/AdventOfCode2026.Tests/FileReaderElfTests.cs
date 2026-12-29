using AdventOfCode2026.Elves;

namespace AdventOfCode2026.Tests;

public class FileReaderElfTests
{
    [Fact]
    public void FirstResult_ReturnsExpectedValue()
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        String expectedFirstResult = "223";
        String actualFirstResult;

        // Act
        List<string> results = fileReaderElf.ReadFileAsStrings("TestData/General/TestFile.txt");
        actualFirstResult = results[0];

        // Assert
        Assert.Equal(expectedFirstResult, actualFirstResult);
    }

    [Fact]
    public void SixthResult_ReturnsExpectedValue()
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        string expectedSixthResult = "668";
        string actualSixthResult;

        // Act
        List<string> results = fileReaderElf.ReadFileAsStrings("TestData/General/TestFile.txt");
        actualSixthResult = results[5];

        // Assert
        Assert.Equal(expectedSixthResult, actualSixthResult);
    }

        [Fact]
    public void FirstIntegerResult_ReturnsExpectedValue()
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        int expectedFirstResult = 223;
        int actualFirstResult;

        // Act
        List<int> results = fileReaderElf.ReadFileAsIntegers("TestData/General/TestFile.txt");
        actualFirstResult = results[0];

        // Assert
        Assert.Equal(expectedFirstResult, actualFirstResult);
    }

    [Fact]
    public void SixthIntegerResult_ReturnsExpectedValue()
    {
        // Arrange
        FileReaderElf fileReaderElf = new FileReaderElf();
        int expectedSixthResult = 668;
        int actualSixthResult;

        // Act
        List<int> results = fileReaderElf.ReadFileAsIntegers("TestData/General/TestFile.txt");
        actualSixthResult = results[5];

        // Assert
        Assert.Equal(expectedSixthResult, actualSixthResult);
    }
}
