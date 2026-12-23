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
        List<string> results = fileReaderElf.ReadFile("TestData/TestFile.txt");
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
        List<string> results = fileReaderElf.ReadFile("TestData/TestFile.txt");
        actualSixthResult = results[5];

        // Assert
        Assert.Equal(expectedSixthResult, actualSixthResult);
    }
}
