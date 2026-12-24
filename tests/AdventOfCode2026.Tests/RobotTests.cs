using AdventOfCode2026.Elves;

namespace AdventOfCode2026.Tests;

public class RobotTests
{
    [Fact]
    public void CurrentLocation_ReturnsExpectedLocation()
    {
        // Arrange
        Robot robot = new Robot();
        string expectedLocation = "g";
        string actualLocation;

        // Act
        robot.SetLocation("g");
        actualLocation = robot.Location;

        // Assert
        Assert.Equal(expectedLocation, actualLocation);
    }

    [Theory]
    [InlineData("o", 1)]
    [InlineData("r", 6)]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void DistanceTraveled_ReturnsExpectedDistance(string instructions, int expectedDistance)
    {
        // Arrange
        Robot robot = new Robot();
        int actualDistance;

        // Act
        robot.FollowInstructions(instructions);
        actualDistance = robot.DistanceTraveled;

        // Assert
        Assert.Equal(expectedDistance, actualDistance);
    }

    [Theory]
    [InlineData("o", 1)]
    [InlineData("r", 6)]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void RearrangedDistanceTraveled_ReturnsExpectedDistance(string instructions, int expectedDistance)
    {
        // Arrange
        Robot robot = new Robot();
        int actualDistance;
        string rearrangedInstructions;

        // Act
        rearrangedInstructions = robot.RearrangeInstructions(instructions);
        robot.FollowInstructions(rearrangedInstructions);
        actualDistance = robot.DistanceTraveled;

        // Assert
        Assert.Equal(expectedDistance, actualDistance);
    }
}
