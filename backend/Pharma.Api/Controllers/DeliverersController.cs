using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharma.Api.Data;
using Pharma.Api.DTOs;
using Pharma.Api.Models;

namespace Pharma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeliverersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DelivererDto>>> GetAll(CancellationToken cancellationToken)
    {
        var deliverers = await db.Deliverers
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => ToDto(d))
            .ToListAsync(cancellationToken);

        return Ok(deliverers);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<DelivererDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var deliverer = await db.Deliverers.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        if (deliverer is null)
        {
            return NotFound();
        }

        return Ok(ToDto(deliverer));
    }

    [HttpPost]
    public async Task<ActionResult<DelivererDto>> Create(DelivererCreateDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Name is required.");
        }

        var deliverer = new Deliverer
        {
            Name = dto.Name.Trim(),
            ContactEmail = NormalizeOptional(dto.ContactEmail),
            Phone = NormalizeOptional(dto.Phone),
            Website = NormalizeOptional(dto.Website),
            Address = NormalizeOptional(dto.Address),
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Deliverers.Add(deliverer);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A deliverer with this name already exists.");
        }

        return CreatedAtAction(nameof(GetById), new { id = deliverer.Id }, ToDto(deliverer));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<DelivererDto>> Update(long id, DelivererUpdateDto dto, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest("Name is required.");
        }

        var deliverer = await db.Deliverers.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        if (deliverer is null)
        {
            return NotFound();
        }

        deliverer.Name = dto.Name.Trim();
        deliverer.ContactEmail = NormalizeOptional(dto.ContactEmail);
        deliverer.Phone = NormalizeOptional(dto.Phone);
        deliverer.Website = NormalizeOptional(dto.Website);
        deliverer.Address = NormalizeOptional(dto.Address);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A deliverer with this name already exists.");
        }

        return Ok(ToDto(deliverer));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var deliverer = await db.Deliverers.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        if (deliverer is null)
        {
            return NotFound();
        }

        db.Deliverers.Remove(deliverer);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static DelivererDto ToDto(Deliverer deliverer) =>
        new(
            deliverer.Id,
            deliverer.Name,
            deliverer.ContactEmail,
            deliverer.Phone,
            deliverer.Website,
            deliverer.Address,
            deliverer.CreatedAt);

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
        || ex.InnerException?.Message.Contains("unique constraint", StringComparison.OrdinalIgnoreCase) == true;
}
