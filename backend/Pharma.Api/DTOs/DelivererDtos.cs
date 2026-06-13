namespace Pharma.Api.DTOs;

public record DelivererDto(
    long Id,
    string Name,
    string? ContactEmail,
    string? Phone,
    string? Website,
    string? Address,
    DateTimeOffset CreatedAt);

public record DelivererCreateDto(
    string Name,
    string? ContactEmail,
    string? Phone,
    string? Website,
    string? Address);

public record DelivererUpdateDto(
    string Name,
    string? ContactEmail,
    string? Phone,
    string? Website,
    string? Address);
