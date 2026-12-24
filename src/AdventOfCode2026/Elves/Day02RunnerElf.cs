namespace AdventOfCode2026.Elves;

public class Day02RunnerElf
{

    public void Go()
    {
        FileReaderElf fileReaderElf = new FileReaderElf();
        Robot robot = new Robot();

        string instructions;

        instructions = fileReaderElf.ReadFileAsStrings("InputData/Day02Part1.txt").First();
        robot.FollowInstructions(instructions);
        Console.WriteLine(robot.DistanceTraveled);
    }
}