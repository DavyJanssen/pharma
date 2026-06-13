namespace Pharma.Api.DTOs;

public record ProductDto(
    long Id,
    long? ProducerId,
    string? ProducerName,
    string CnkCode,
    string? GtinCode,
    string BrandName,
    string? Dosage,
    int PackSize,
    bool IsSerialized,
    DateTimeOffset CreatedAt);

public record ProductCreateDto(
    long? ProducerId,
    string CnkCode,
    string? GtinCode,
    string BrandName,
    string? Dosage,
    int PackSize,
    bool IsSerialized);

public record ProductUpdateDto(
    long? ProducerId,
    string CnkCode,
    string? GtinCode,
    string BrandName,
    string? Dosage,
    int PackSize,
    bool IsSerialized);
