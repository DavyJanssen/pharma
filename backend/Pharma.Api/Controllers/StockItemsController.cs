using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharma.Api.Data;
using Pharma.Api.DTOs;
using Pharma.Api.Models;

namespace Pharma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockItemsController(AppDbContext db) : ControllerBase
{
    [HttpGet("statuses")]
    public ActionResult<IEnumerable<string>> GetStatuses() => Ok(StockItemStatuses.All);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StockItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await db.StockItems
            .AsNoTracking()
            .Include(s => s.Batch)
            .ThenInclude(b => b.Product)
            .OrderByDescending(s => s.UpdatedAt)
            .Select(s => ToDto(s))
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<StockItemDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var item = await db.StockItems
            .AsNoTracking()
            .Include(s => s.Batch)
            .ThenInclude(b => b.Product)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<StockItemDto>> Create(StockItemCreateDto dto, CancellationToken cancellationToken)
    {
        var validationError = await ValidateStockItemAsync(dto.BatchId, dto.SerialNumber, dto.Quantity, dto.Status, null, cancellationToken);
        if (validationError is not null)
        {
            return BadRequest(validationError);
        }

        var item = new StockItem
        {
            BatchId = dto.BatchId,
            SerialNumber = string.IsNullOrWhiteSpace(dto.SerialNumber) ? null : dto.SerialNumber.Trim(),
            Quantity = dto.Quantity,
            Status = dto.Status,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        db.StockItems.Add(item);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("This serial number already exists for the selected batch, or a bulk stock row already exists.");
        }

        await db.Entry(item).Reference(s => s.Batch).LoadAsync(cancellationToken);
        await db.Entry(item.Batch).Reference(b => b.Product).LoadAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, ToDto(item));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<StockItemDto>> Update(long id, StockItemUpdateDto dto, CancellationToken cancellationToken)
    {
        var item = await db.StockItems
            .Include(s => s.Batch)
            .ThenInclude(b => b.Product)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        var validationError = await ValidateStockItemAsync(dto.BatchId, dto.SerialNumber, dto.Quantity, dto.Status, id, cancellationToken);
        if (validationError is not null)
        {
            return BadRequest(validationError);
        }

        item.BatchId = dto.BatchId;
        item.SerialNumber = string.IsNullOrWhiteSpace(dto.SerialNumber) ? null : dto.SerialNumber.Trim();
        item.Quantity = dto.Quantity;
        item.Status = dto.Status;
        item.UpdatedAt = DateTimeOffset.UtcNow;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("This serial number already exists for the selected batch, or a bulk stock row already exists.");
        }

        await db.Entry(item).Reference(s => s.Batch).LoadAsync(cancellationToken);
        await db.Entry(item.Batch).Reference(b => b.Product).LoadAsync(cancellationToken);
        return Ok(ToDto(item));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var item = await db.StockItems.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        db.StockItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task<string?> ValidateStockItemAsync(
        long batchId,
        string? serialNumber,
        int quantity,
        string status,
        long? currentId,
        CancellationToken cancellationToken)
    {
        if (quantity <= 0)
        {
            return "Quantity must be greater than zero.";
        }

        if (!StockItemStatuses.All.Contains(status))
        {
            return $"Status must be one of: {string.Join(", ", StockItemStatuses.All)}.";
        }

        var batch = await db.Batches
            .AsNoTracking()
            .Include(b => b.Product)
            .FirstOrDefaultAsync(b => b.Id == batchId, cancellationToken);

        if (batch is null)
        {
            return "Batch does not exist.";
        }

        var normalizedSerial = string.IsNullOrWhiteSpace(serialNumber) ? null : serialNumber.Trim();

        if (batch.Product.IsSerialized)
        {
            if (normalizedSerial is null)
            {
                return "Serialized products require a serial number.";
            }

            if (quantity != 1)
            {
                return "Serialized stock items must have quantity 1.";
            }
        }
        else if (normalizedSerial is not null)
        {
            return "Non-serialized products cannot have a serial number.";
        }

        return null;
    }

    private static StockItemDto ToDto(StockItem item) =>
        new(
            item.Id,
            item.BatchId,
            item.Batch.BatchNumber,
            item.Batch.Product.BrandName,
            item.SerialNumber,
            item.Quantity,
            item.Status,
            item.UpdatedAt);

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
        || ex.InnerException?.Message.Contains("unique constraint", StringComparison.OrdinalIgnoreCase) == true;
}
