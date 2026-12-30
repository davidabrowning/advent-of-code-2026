using AdventOfCode2026.Objects;

namespace AdventOfCode2026.Elves;

public class Day02RunnerElf
{

    public void Go()
    {
        FileReaderElf fileReaderElf = new FileReaderElf();
        Robot robot = new Robot();

        string instructions;
        string rearrangedInstructions;

        instructions = fileReaderElf.ReadFileAsStrings("InputData/Day02Part1-2.txt").First();
        robot.FollowInstructions(instructions);
        Console.WriteLine(robot.DistanceTraveled);

        robot.Reset();
        rearrangedInstructions = robot.RearrangeInstructions(instructions);
        robot.FollowInstructions(rearrangedInstructions);
        Console.WriteLine(robot.DistanceTraveled);

    }
}