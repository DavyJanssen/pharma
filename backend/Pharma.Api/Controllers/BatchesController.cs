using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharma.Api.Data;
using Pharma.Api.DTOs;
using Pharma.Api.Models;

namespace Pharma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BatchesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BatchDto>>> GetAll(CancellationToken cancellationToken)
    {
        var batches = await db.Batches
            .AsNoTracking()
            .Include(b => b.Product)
            .OrderByDescending(b => b.ExpiryDate)
            .Select(b => ToDto(b))
            .ToListAsync(cancellationToken);

        return Ok(batches);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<BatchDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var batch = await db.Batches
            .AsNoTracking()
            .Include(b => b.Product)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        if (batch is null)
        {
            return NotFound();
        }

        return Ok(ToDto(batch));
    }

    [HttpPost]
    public async Task<ActionResult<BatchDto>> Create(BatchCreateDto dto, CancellationToken cancellationToken)
    {
        var productExists = await db.Products.AnyAsync(p => p.Id == dto.ProductId, cancellationToken);
        if (!productExists)
        {
            return BadRequest("Product does not exist.");
        }

        var batch = new Batch
        {
            ProductId = dto.ProductId,
            BatchNumber = dto.BatchNumber.Trim(),
            ExpiryDate = dto.ExpiryDate,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Batches.Add(batch);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("This batch number already exists for the selected product.");
        }

        await db.Entry(batch).Reference(b => b.Product).LoadAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = batch.Id }, ToDto(batch));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<BatchDto>> Update(long id, BatchUpdateDto dto, CancellationToken cancellationToken)
    {
        var batch = await db.Batches
            .Include(b => b.Product)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        if (batch is null)
        {
            return NotFound();
        }

        var productExists = await db.Products.AnyAsync(p => p.Id == dto.ProductId, cancellationToken);
        if (!productExists)
        {
            return BadRequest("Product does not exist.");
        }

        batch.ProductId = dto.ProductId;
        batch.BatchNumber = dto.BatchNumber.Trim();
        batch.ExpiryDate = dto.ExpiryDate;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("This batch number already exists for the selected product.");
        }

        await db.Entry(batch).Reference(b => b.Product).LoadAsync(cancellationToken);
        return Ok(ToDto(batch));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var batch = await db.Batches.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (batch is null)
        {
            return NotFound();
        }

        db.Batches.Remove(batch);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static BatchDto ToDto(Batch batch) =>
        new(
            batch.Id,
            batch.ProductId,
            batch.Product.BrandName,
            batch.BatchNumber,
            batch.ExpiryDate,
            batch.CreatedAt);

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
        || ex.InnerException?.Message.Contains("unique constraint", StringComparison.OrdinalIgnoreCase) == true;
}
