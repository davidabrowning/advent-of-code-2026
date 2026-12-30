namespace AdventOfCode2026.Objects;

public class ShippingContainer
{
    public List<Barcode> Barcodes { get; private set; } = new();
    public int TotalMinimumInstructions { get { return calculateTotalMinimumInstructions(); } }
    public int SingleInstructions { get { return calculateSingleInstructions(); } }

    public ShippingContainer(List<Barcode> barcodes)
    {
        Barcodes = barcodes;
    }

    private int calculateTotalMinimumInstructions()
    {
        int totalInstructions = 0;
        foreach (Barcode barcode in Barcodes)
        {
            totalInstructions += barcode.MinimumInstructions;
        }
        return totalInstructions;
    }

    private int calculateSingleInstructions()
    {
        string instructions = string.Empty;
        foreach (Barcode barcode in Barcodes)
        {
            instructions += barcode.Code;
        }
        Barcode singleBarcode = new Barcode(instructions);
        return singleBarcode.MinimumInstructions;
    }
}