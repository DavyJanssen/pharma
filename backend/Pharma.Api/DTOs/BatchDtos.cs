namespace Pharma.Api.DTOs;

public record BatchDto(
    long Id,
    long ProductId,
    string ProductBrandName,
    string BatchNumber,
    DateOnly ExpiryDate,
    DateTimeOffset CreatedAt);

public record BatchCreateDto(
    long ProductId,
    string BatchNumber,
    DateOnly ExpiryDate);

public record BatchUpdateDto(
    long ProductId,
    string BatchNumber,
    DateOnly ExpiryDate);
