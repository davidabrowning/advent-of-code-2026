namespace AdventOfCode2026.Objects;

public class Barcode
{
    public string Code { get; set; } = string.Empty;
    public int MinimumInstructions { get { return calculateMinimumInstructions(); } }

    public Barcode(string code)
    {
        Code = code;
    }

    private int calculateMinimumInstructions()
    {
        int numInstructions = 0;
        while (true)
        {
            numInstructions++;

            bool successful = true;
            List<char> instructions = new List<char>();
            foreach (char letter in Code)
            {
                instructions.Add(letter);
            }
            
            for (int letterNum = 0; letterNum < Code.Length; letterNum++)
            {
                if (Code[letterNum] == '?')
                    continue;
                    
                if (instructions[letterNum % numInstructions] == '?')
                {
                    instructions[letterNum % numInstructions] = Code[letterNum];
                    continue;   
                }

                if (Code[letterNum] != instructions[letterNum % numInstructions])
                {
                    successful = false;
                    break;
                }
            }

            if (successful)
            {
                return numInstructions;
            }
        }

    }
}