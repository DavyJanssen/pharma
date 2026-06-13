namespace Pharma.Api.Models;

public class Batch
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public DateOnly ExpiryDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Product Product { get; set; } = null!;
    public ICollection<StockItem> StockItems { get; set; } = [];
}
