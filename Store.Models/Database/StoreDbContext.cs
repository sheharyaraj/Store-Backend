using Microsoft.EntityFrameworkCore;
using Store.Models.Models;

namespace Store.Models.Database
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {
        }

        // DbSets for each entity
        public DbSet<LineItem> LineItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure LineItem entity
            modelBuilder.Entity<LineItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IsActive);
                entity.Property(e => e.CreatedDate);

                // Configure relationships
                entity.HasMany(e => e.Categories)
                      .WithOne(e => e.LineItem)
                      .HasForeignKey(e => e.LineItemId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Products)
                      .WithOne(e => e.LineItem)
                      .HasForeignKey(e => e.LineItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Category entity
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IsActive);
                entity.Property(e => e.CreatedDate);

                // Configure relationships
                entity.HasOne(e => e.LineItem)
                      .WithMany(e => e.Categories)
                      .HasForeignKey(e => e.LineItemId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Products)
                      .WithOne(e => e.Category)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure Product entity
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.CostPrice).HasPrecision(8, 2).IsRequired();
                entity.Property(e => e.RetailPrice).HasPrecision(8, 2).IsRequired();
                entity.Property(e => e.Inventory).IsRequired();
                entity.Property(e => e.SKU).HasMaxLength(50);
                entity.Property(e => e.IsActive);
                entity.Property(e => e.CreatedDate);

                // Configure unique constraint for SKU
                entity.HasIndex(e => e.SKU).IsUnique();

                // Configure relationships
                entity.HasOne(e => e.LineItem)
                      .WithMany(e => e.Products)
                      .HasForeignKey(e => e.LineItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Category)
                      .WithMany(e => e.Products)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}