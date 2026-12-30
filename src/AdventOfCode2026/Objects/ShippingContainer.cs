namespace AdventOfCode2026.Objects;

public class ShippingContainer
{
    public List<Barcode> Barcodes { get; private set; } = new();

    public ShippingContainer(List<Barcode> barcodes)
    {
        Barcodes = barcodes;
    }
}