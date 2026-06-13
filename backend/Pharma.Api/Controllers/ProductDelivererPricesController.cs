using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharma.Api.Data;
using Pharma.Api.DTOs;
using Pharma.Api.Models;

namespace Pharma.Api.Controllers;

[ApiController]
[Route("api/product-deliverer-prices")]
public class ProductDelivererPricesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDelivererPriceDto>>> GetAll(
        [FromQuery] long? productId,
        [FromQuery] long? delivererId,
        CancellationToken cancellationToken)
    {
        var query = db.ProductDelivererPrices
            .AsNoTracking()
            .Include(p => p.Product)
            .Include(p => p.Deliverer)
            .AsQueryable();

        if (productId.HasValue)
        {
            query = query.Where(p => p.ProductId == productId.Value);
        }

        if (delivererId.HasValue)
        {
            query = query.Where(p => p.DelivererId == delivererId.Value);
        }

        var prices = await query
            .OrderBy(p => p.Product!.BrandName)
            .ThenBy(p => p.Deliverer!.Name)
            .Select(p => ToDto(p))
            .ToListAsync(cancellationToken);

        return Ok(prices);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ProductDelivererPriceDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var price = await db.ProductDelivererPrices
            .AsNoTracking()
            .Include(p => p.Product)
            .Include(p => p.Deliverer)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (price is null)
        {
            return NotFound();
        }

        return Ok(ToDto(price));
    }

    [HttpPost]
    public async Task<ActionResult<ProductDelivererPriceDto>> Create(
        ProductDelivererPriceCreateDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.PricePerPack <= 0)
        {
            return BadRequest("Price per pack must be greater than zero.");
        }

        var productExists = await db.Products.AnyAsync(p => p.Id == dto.ProductId, cancellationToken);
        if (!productExists)
        {
            return BadRequest("Product does not exist.");
        }

        var delivererExists = await db.Deliverers.AnyAsync(d => d.Id == dto.DelivererId, cancellationToken);
        if (!delivererExists)
        {
            return BadRequest("Deliverer does not exist.");
        }

        var now = DateTimeOffset.UtcNow;
        var price = new ProductDelivererPrice
        {
            ProductId = dto.ProductId,
            DelivererId = dto.DelivererId,
            PricePerPack = dto.PricePerPack,
            CreatedAt = now,
            UpdatedAt = now
        };

        db.ProductDelivererPrices.Add(price);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A price for this product and deliverer already exists.");
        }

        await db.Entry(price).Reference(p => p.Product).LoadAsync(cancellationToken);
        await db.Entry(price).Reference(p => p.Deliverer).LoadAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = price.Id }, ToDto(price));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ProductDelivererPriceDto>> Update(
        long id,
        ProductDelivererPriceUpdateDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.PricePerPack <= 0)
        {
            return BadRequest("Price per pack must be greater than zero.");
        }

        var price = await db.ProductDelivererPrices
            .Include(p => p.Product)
            .Include(p => p.Deliverer)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (price is null)
        {
            return NotFound();
        }

        var productExists = await db.Products.AnyAsync(p => p.Id == dto.ProductId, cancellationToken);
        if (!productExists)
        {
            return BadRequest("Product does not exist.");
        }

        var delivererExists = await db.Deliverers.AnyAsync(d => d.Id == dto.DelivererId, cancellationToken);
        if (!delivererExists)
        {
            return BadRequest("Deliverer does not exist.");
        }

        price.ProductId = dto.ProductId;
        price.DelivererId = dto.DelivererId;
        price.PricePerPack = dto.PricePerPack;

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            return Conflict("A price for this product and deliverer already exists.");
        }

        await db.Entry(price).Reference(p => p.Product).LoadAsync(cancellationToken);
        await db.Entry(price).Reference(p => p.Deliverer).LoadAsync(cancellationToken);
        return Ok(ToDto(price));
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var price = await db.ProductDelivererPrices.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (price is null)
        {
            return NotFound();
        }

        db.ProductDelivererPrices.Remove(price);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static ProductDelivererPriceDto ToDto(ProductDelivererPrice price) =>
        new(
            price.Id,
            price.ProductId,
            price.Product.BrandName,
            price.DelivererId,
            price.Deliverer.Name,
            price.PricePerPack,
            price.CreatedAt,
            price.UpdatedAt);

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true
        || ex.InnerException?.Message.Contains("unique constraint", StringComparison.OrdinalIgnoreCase) == true;
}
