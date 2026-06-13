namespace Pharma.Api.DTOs;

public record ProductDto(
    long Id,
    string CnkCode,
    string? GtinCode,
    string BrandName,
    string? Dosage,
    int PackSize,
    bool IsSerialized,
    DateTimeOffset CreatedAt);

public record ProductCreateDto(
    string CnkCode,
    string? GtinCode,
    string BrandName,
    string? Dosage,
    int PackSize,
    bool IsSerialized);

public record ProductUpdateDto(
    string CnkCode,
    string? GtinCode,
    string BrandName,
    string? Dosage,
    int PackSize,
    bool IsSerialized);
