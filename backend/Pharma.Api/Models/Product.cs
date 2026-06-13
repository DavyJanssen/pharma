namespace Pharma.Api.Models;

public class Product
{
    public long Id { get; set; }
    public long? ProducerId { get; set; }
    public string CnkCode { get; set; } = string.Empty;
    public string? GtinCode { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string? Dosage { get; set; }
    public int PackSize { get; set; }
    public bool IsSerialized { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public Producer? Producer { get; set; }
    public ICollection<Batch> Batches { get; set; } = [];
    public ICollection<ProductDelivererPrice> DelivererPrices { get; set; } = [];
}
