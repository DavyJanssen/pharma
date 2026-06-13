using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharma.Api.Data;
using Pharma.Api.DTOs;
using Pharma.Api.Models;

namespace Pharma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProducersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProducerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var producers = await db.Producers
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => ToDto(p))
            .ToListAsync(cancellationToken);

        return Ok(producers);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProducerDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var producer = await db.Producers.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (producer is null)
        {
            return NotFound();
        }

        return Ok(ToDto(producer));
    }

    [HttpPost]
    public async Task<ActionResult<ProducerDto>> Create(ProducerCreateDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Name is required.");
        }

        var producer = new Producer
        {
            Name = dto.Name.Trim(),
            ContactEmail = NormalizeOptional(dto.ContactEmail),
            Phone = NormalizeOptional(dto.Phone),
            Website = NormalizeOptional(dto.Website),
            Address = NormalizeOptional(dto.Address),
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Producers.Add(producer);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A producer with this name already exists.");
        }

        return CreatedAtAction(nameof(GetById), new { id = producer.Id }, ToDto(producer));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ProducerDto>> Update(long id, ProducerUpdateDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Name is required.");
        }

        var producer = await db.Producers.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (producer is null)
        {
            return NotFound();
        }

        producer.Name = dto.Name.Trim();
        producer.ContactEmail = NormalizeOptional(dto.ContactEmail);
        producer.Phone = NormalizeOptional(dto.Phone);
        producer.Website = NormalizeOptional(dto.Website);
        producer.Address = NormalizeOptional(dto.Address);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A producer with this name already exists.");
        }

        return Ok(ToDto(producer));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var producer = await db.Producers.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (producer is null)
        {
            return NotFound();
        }

        db.Producers.Remove(producer);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static ProducerDto ToDto(Producer producer) =>
        new(
            producer.Id,
            producer.Name,
            producer.ContactEmail,
            producer.Phone,
            producer.Website,
            producer.Address,
            producer.CreatedAt);

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
        || ex.InnerException?.Message.Contains("unique constraint", StringComparison.OrdinalIgnoreCase) == true;
}
