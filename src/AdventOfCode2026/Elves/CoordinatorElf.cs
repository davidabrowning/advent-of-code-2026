namespace AdventOfCode2026.Elves;

public class CoordinatorElf
{
    public void Go()
    {
        Day01RunnerElf day01RunnerElf = new Day01RunnerElf();
        Day02RunnerElf day02RunnerElf = new Day02RunnerElf();
        Day03RunnerElf day03RunnerElf = new Day03RunnerElf();
        Day04RunnerElf day04RunnerElf = new Day04RunnerElf();
        string input = "";

        while (input != "q" && input != "Q")
        {
            Console.Write("Which day would you like to run (1-12, Q to quit)? ");
            input = Console.ReadLine() ?? "-1";

            if (input == "1")
                day01RunnerElf.Go();

            if (input == "2")
                day02RunnerElf.Go();

            if (input == "3")
                day03RunnerElf.Go();

            if (input == "4")
                day04RunnerElf.Go();
        }
        Console.WriteLine("Quitting...");
    }
}