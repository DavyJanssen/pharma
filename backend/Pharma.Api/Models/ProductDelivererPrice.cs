namespace Pharma.Api.Models;

public class ProductDelivererPrice
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public long DelivererId { get; set; }
    public decimal PricePerPack { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    public Product Product { get; set; } = null!;
    public Deliverer Deliverer { get; set; } = null!;
}
