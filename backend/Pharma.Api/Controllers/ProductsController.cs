using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharma.Api.Data;
using Pharma.Api.DTOs;
using Pharma.Api.Models;

namespace Pharma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await db.Products
            .AsNoTracking()
            .Include(p => p.Producer)
            .OrderBy(p => p.BrandName)
            .Select(p => ToDto(p))
            .ToListAsync(cancellationToken);

        return Ok(products);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProductDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .Include(p => p.Producer)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(ToDto(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductCreateDto dto, CancellationToken cancellationToken)
    {
        if (dto.PackSize <= 0)
        {
            return BadRequest("Pack size must be greater than zero.");
        }

        if (dto.ProducerId.HasValue)
        {
            var producerExists = await db.Producers.AnyAsync(p => p.Id == dto.ProducerId.Value, cancellationToken);
            if (!producerExists)
            {
                return BadRequest("Producer does not exist.");
            }
        }

        var product = new Product
        {
            ProducerId = dto.ProducerId,
            CnkCode = dto.CnkCode.Trim(),
            GtinCode = string.IsNullOrWhiteSpace(dto.GtinCode) ? null : dto.GtinCode.Trim(),
            BrandName = dto.BrandName.Trim(),
            Dosage = string.IsNullOrWhiteSpace(dto.Dosage) ? null : dto.Dosage.Trim(),
            PackSize = dto.PackSize,
            IsSerialized = dto.IsSerialized,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Products.Add(product);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A product with this CNK or GTIN already exists.");
        }

        if (product.ProducerId.HasValue)
        {
            await db.Entry(product).Reference(p => p.Producer).LoadAsync(cancellationToken);
        }

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ToDto(product));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ProductDto>> Update(long id, ProductUpdateDto dto, CancellationToken cancellationToken)
    {
        if (dto.PackSize <= 0)
        {
            return BadRequest("Pack size must be greater than zero.");
        }

        var product = await db.Products
            .Include(p => p.Producer)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        if (dto.ProducerId.HasValue)
        {
            var producerExists = await db.Producers.AnyAsync(p => p.Id == dto.ProducerId.Value, cancellationToken);
            if (!producerExists)
            {
                return BadRequest("Producer does not exist.");
            }
        }

        product.ProducerId = dto.ProducerId;
        product.CnkCode = dto.CnkCode.Trim();
        product.GtinCode = string.IsNullOrWhiteSpace(dto.GtinCode) ? null : dto.GtinCode.Trim();
        product.BrandName = dto.BrandName.Trim();
        product.Dosage = string.IsNullOrWhiteSpace(dto.Dosage) ? null : dto.Dosage.Trim();
        product.PackSize = dto.PackSize;
        product.IsSerialized = dto.IsSerialized;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A product with this CNK or GTIN already exists.");
        }

        if (product.ProducerId.HasValue)
        {
            await db.Entry(product).Reference(p => p.Producer).LoadAsync(cancellationToken);
        }
        else
        {
            product.Producer = null;
        }

        return Ok(ToDto(product));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static ProductDto ToDto(Product product) =>
        new(
            product.Id,
            product.ProducerId,
            product.Producer?.Name,
            product.CnkCode,
            product.GtinCode,
            product.BrandName,
            product.Dosage,
            product.PackSize,
            product.IsSerialized,
            product.CreatedAt);

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
        || ex.InnerException?.Message.Contains("unique constraint", StringComparison.OrdinalIgnoreCase) == true;
}
