namespace AdventOfCode2026.Elves;

public class CoordinatorElf
{
    public void Go()
    {
        string input = "-1";
        while (input != "1")
        {
            Console.Write("Which day would you like to run (1-12)? ");
            input = Console.ReadLine() ?? "-1";
        }
    }
}