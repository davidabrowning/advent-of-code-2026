namespace AdventOfCode2026.Objects;

public class ShippingContainer
{
    public List<Barcode> Barcodes { get; private set; } = new();
    public int TotalMinimumInstructions { get { return calculateTotalMinimumInstructions(); } }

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
}