namespace Pharma.Api.Models;

public class StockItem
{
    public long Id { get; set; }
    public long BatchId { get; set; }
    public string? SerialNumber { get; set; }
    public int Quantity { get; set; } = 1;
    public string Status { get; set; } = "In Stock";
    public DateTimeOffset UpdatedAt { get; set; }

    public Batch Batch { get; set; } = null!;
}
