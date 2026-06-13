namespace Pharma.Api.Models;

public class Deliverer
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? Phone { get; set; }
    public string? Website { get; set; }
    public string? Address { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<ProductDelivererPrice> ProductPrices { get; set; } = [];
}
