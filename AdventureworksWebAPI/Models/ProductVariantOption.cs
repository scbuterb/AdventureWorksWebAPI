namespace AdventureWorksWebAPI.Models;

public class ProductVariantOption
{
    public int ProductId { get; set; }

    public string? Size { get; set; }

    public string? SizeUnitMeasureCode { get; set; }

    public string? Color { get; set; }

    public decimal ListPrice { get; set; }
}
