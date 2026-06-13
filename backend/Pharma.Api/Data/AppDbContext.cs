using Microsoft.EntityFrameworkCore;
using Pharma.Api.Models;

namespace Pharma.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<StockItem> StockItems => Set<StockItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CnkCode).HasColumnName("cnk_code").HasMaxLength(10);
            entity.Property(e => e.GtinCode).HasColumnName("gtin_code").HasMaxLength(14);
            entity.Property(e => e.BrandName).HasColumnName("brand_name").HasMaxLength(255);
            entity.Property(e => e.Dosage).HasColumnName("dosage").HasMaxLength(50);
            entity.Property(e => e.PackSize).HasColumnName("pack_size");
            entity.Property(e => e.IsSerialized).HasColumnName("is_serialized");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<Batch>(entity =>
        {
            entity.ToTable("batches");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.BatchNumber).HasColumnName("batch_number").HasMaxLength(50);
            entity.Property(e => e.ExpiryDate).HasColumnName("expiry_date");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");

            entity.HasOne(e => e.Product)
                .WithMany(p => p.Batches)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.ToTable("stock_items");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BatchId).HasColumnName("batch_id");
            entity.Property(e => e.SerialNumber).HasColumnName("serial_number").HasMaxLength(20);
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Status).HasColumnName("status").HasColumnType("stock_item_status");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(e => e.Batch)
                .WithMany(b => b.StockItems)
                .HasForeignKey(e => e.BatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
