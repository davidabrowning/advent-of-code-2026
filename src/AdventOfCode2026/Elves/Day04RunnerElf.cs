using AdventOfCode2026.Objects;

namespace AdventOfCode2026.Elves;

public class Day04RunnerElf
{
    public void Go()
    {
        FileReaderElf fileReaderElf = new FileReaderElf();
        List<Barcode> barcodes = new List<Barcode>();
        List<string> barcodeStrings = fileReaderElf.ReadFileAsStrings("InputData/Day04.txt");
        foreach (string barcodeString in barcodeStrings)
            barcodes.Add(new Barcode(barcodeString));
        ShippingContainer container = new ShippingContainer(barcodes);

        int totalInstructions = container.TotalMinimumInstructions;
        Console.WriteLine(totalInstructions);

        int singleInstructions = container.SingleInstructions;
        Console.WriteLine(singleInstructions);
    }
}