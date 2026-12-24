using System.Text;
using System.Linq;

namespace AdventOfCode2026.Elves;

public class Robot
{
    public string Location { get; private set; } = "r";
    public int DistanceTraveled { get; private set; } = 0;

    public void Reset()
    {
        Location = "r";
        DistanceTraveled = 0;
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

    public string RearrangeInstructions(string instructions)
    {
        StringBuilder rearrangedInstructions = new StringBuilder();
        for (int i = 0; i < instructions.Count(c => c == 'r'); i++)
            rearrangedInstructions.Append("r");
        for (int i = 0; i < instructions.Count(c => c == 'v'); i++)
            rearrangedInstructions.Append("v");
        for (int i = 0; i < instructions.Count(c => c == 'b'); i++)
            rearrangedInstructions.Append("b");
        for (int i = 0; i < instructions.Count(c => c == 'g'); i++)
            rearrangedInstructions.Append("g");
        for (int i = 0; i < instructions.Count(c => c == 'y'); i++)
            rearrangedInstructions.Append("y");
        for (int i = 0; i < instructions.Count(c => c == 'o'); i++)
            rearrangedInstructions.Append("o");
        return rearrangedInstructions.ToString();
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