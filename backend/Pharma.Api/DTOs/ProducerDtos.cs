namespace Pharma.Api.DTOs;

public record ProducerDto(
    long Id,
    string Name,
    string? ContactEmail,
    string? Phone,
    string? Website,
    string? Address,
    DateTimeOffset CreatedAt);

public record ProducerCreateDto(
    string Name,
    string? ContactEmail,
    string? Phone,
    string? Website,
    string? Address);

public record ProducerUpdateDto(
    string Name,
    string? ContactEmail,
    string? Phone,
    string? Website,
    string? Address);
