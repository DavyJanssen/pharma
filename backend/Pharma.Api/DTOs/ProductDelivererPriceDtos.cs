namespace Pharma.Api.DTOs;

public record ProductDelivererPriceDto(
    long Id,
    long ProductId,
    string ProductBrandName,
    long DelivererId,
    string DelivererName,
    decimal PricePerPack,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public record ProductDelivererPriceCreateDto(
    long ProductId,
    long DelivererId,
    decimal PricePerPack);

public record ProductDelivererPriceUpdateDto(
    long ProductId,
    long DelivererId,
    decimal PricePerPack);
