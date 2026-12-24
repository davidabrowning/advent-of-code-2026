namespace AdventOfCode2026.Elves;

public class Robot
{
    public string Location { get; private set; } = "r";
    public int DistanceTraveled { get; private set; } = 0;

    public void SetLocation(string location)
    {
        Location = location;
    }

    public void FollowInstructions(string instructions)
    {
        foreach (char charInstruction in instructions)
        {
            string instruction = charInstruction.ToString();
            int currentInteger = convertInstructionToInteger(Location);
            int instructionInteger = convertInstructionToInteger(instruction);

            if (currentInteger < instructionInteger)
                DistanceTraveled += instructionInteger - currentInteger;

            if (currentInteger >= instructionInteger)
                DistanceTraveled += instructionInteger - currentInteger + 6;

            Location = instruction;
        }
        return;
    }

    private int convertInstructionToInteger(string instruction)
    {
        if (instruction == "r") return 0;
        if (instruction == "o") return 1;
        if (instruction == "y") return 2;
        if (instruction == "g") return 3;
        if (instruction == "b") return 4;
        if (instruction == "v") return 5;
        return -1;
    }
}