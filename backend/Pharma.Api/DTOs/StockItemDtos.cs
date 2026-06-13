namespace Pharma.Api.DTOs;

public record StockItemDto(
    long Id,
    long BatchId,
    string BatchNumber,
    string ProductBrandName,
    string? SerialNumber,
    int Quantity,
    string Status,
    DateTimeOffset UpdatedAt);

public record StockItemCreateDto(
    long BatchId,
    string? SerialNumber,
    int Quantity,
    string Status);

public record StockItemUpdateDto(
    long BatchId,
    string? SerialNumber,
    int Quantity,
    string Status);

public static class StockItemStatuses
{
    public static readonly string[] All =
    [
        "In Stock",
        "Dispensed",
        "Expired",
        "Damaged"
    ];
}
