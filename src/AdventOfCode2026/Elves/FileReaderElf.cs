namespace AdventOfCode2026.Elves;

public class FileReaderElf
{
    public List<string> ReadFileAsStrings(string filePath)
    {
        List<string> lines = new List<string>();

        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                lines.Add(line);
            }
        }

        return lines;
    }

    public List<int> ReadFileAsIntegers(string filePath)
    {
        List<int> integers = new List<int>();

        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (int.TryParse(line, out int integer))
                {
                    integers.Add(integer);
                }
            }
        }

        return integers;
    }
}