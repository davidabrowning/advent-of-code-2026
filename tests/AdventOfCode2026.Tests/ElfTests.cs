using AdventOfCode2026.Elves;

namespace AdventOfCode2026.Tests;

public class ElfTests
{
    [Fact]
    public void Greet_ReturnsExpectedGreeting()
    {
        // Arrange
        Elf elf = new Elf();
        string expectedGreeting = "Hello";
        string actualGreeting;

        // Act
        actualGreeting = elf.Greet();

        // Assert
        Assert.Equal(expectedGreeting, actualGreeting);
    }
}
