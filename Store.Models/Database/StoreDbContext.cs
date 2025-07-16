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
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }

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

                // Configure relationships with new tables
                entity.HasMany(e => e.InventoryRecords)
                      .WithOne(e => e.Product)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.SaleDetails)
                      .WithOne(e => e.Product)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Inventory entity
            modelBuilder.Entity<Inventory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.CreatedDate);

                entity.HasOne(e => e.Product)
                      .WithMany(e => e.InventoryRecords)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Sale entity
            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SaleNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.TotalAmount).HasPrecision(8, 2).IsRequired();
                entity.Property(e => e.SaleDate).IsRequired();
                entity.Property(e => e.CustomerName).HasMaxLength(200);
                entity.Property(e => e.IsActive);
                entity.Property(e => e.CreatedDate);

                entity.HasMany(e => e.SaleDetails)
                      .WithOne(e => e.Sale)
                      .HasForeignKey(e => e.SaleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure SaleDetail entity
            modelBuilder.Entity<SaleDetail>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.UnitPrice).HasPrecision(8, 2).IsRequired();
                entity.Property(e => e.TotalPrice).HasPrecision(8, 2).IsRequired();
                entity.Property(e => e.IsActive);
                entity.Property(e => e.CreatedDate);

                entity.HasOne(e => e.Sale)
                      .WithMany(e => e.SaleDetails)
                      .HasForeignKey(e => e.SaleId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Product)
                      .WithMany(e => e.SaleDetails)
                      .HasForeignKey(e => e.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed Data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Seed LineItems (Master Categories)
            modelBuilder.Entity<LineItem>().HasData(
                new LineItem { Id = 1, Name = "Electronics", Description = "Electronic devices and accessories", IsActive = true, CreatedDate = seedDate },
                new LineItem { Id = 2, Name = "Clothing", Description = "Apparel and fashion items", IsActive = true, CreatedDate = seedDate },
                new LineItem { Id = 3, Name = "Books", Description = "Books and educational materials", IsActive = true, CreatedDate = seedDate }
            );

            // Seed Categories (Sub-Categories)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Smartphones", Description = "Mobile phones and accessories", LineItemId = 1, IsActive = true, CreatedDate = seedDate },
                new Category { Id = 2, Name = "Laptops", Description = "Portable computers", LineItemId = 1, IsActive = true, CreatedDate = seedDate },
                new Category { Id = 3, Name = "T-Shirts", Description = "Casual wear t-shirts", LineItemId = 2, IsActive = true, CreatedDate = seedDate },
                new Category { Id = 4, Name = "Jeans", Description = "Denim pants", LineItemId = 2, IsActive = true, CreatedDate = seedDate },
                new Category { Id = 5, Name = "Fiction", Description = "Fiction books", LineItemId = 3, IsActive = true, CreatedDate = seedDate }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "iPhone 15", Description = "Latest Apple smartphone", CostPrice = 800.00m, RetailPrice = 999.00m, Inventory = 50, SKU = "IPH15-001", LineItemId = 1, CategoryId = 1, IsActive = true, CreatedDate = seedDate },
                new Product { Id = 2, Name = "Samsung Galaxy S24", Description = "Samsung flagship phone", CostPrice = 700.00m, RetailPrice = 899.00m, Inventory = 30, SKU = "SAM-S24-001", LineItemId = 1, CategoryId = 1, IsActive = true, CreatedDate = seedDate },
                new Product { Id = 3, Name = "MacBook Pro", Description = "Apple laptop computer", CostPrice = 1500.00m, RetailPrice = 1999.00m, Inventory = 15, SKU = "MBP-001", LineItemId = 1, CategoryId = 2, IsActive = true, CreatedDate = seedDate },
                new Product { Id = 4, Name = "Cotton T-Shirt", Description = "100% cotton casual t-shirt", CostPrice = 8.00m, RetailPrice = 19.99m, Inventory = 100, SKU = "TSH-COT-001", LineItemId = 2, CategoryId = 3, IsActive = true, CreatedDate = seedDate },
                new Product { Id = 5, Name = "Blue Jeans", Description = "Classic blue denim jeans", CostPrice = 25.00m, RetailPrice = 49.99m, Inventory = 75, SKU = "JNS-BLU-001", LineItemId = 2, CategoryId = 4, IsActive = true, CreatedDate = seedDate }
            );

            // Seed Initial Inventory Records
            modelBuilder.Entity<Inventory>().HasData(
                new Inventory { Id = 1, ProductId = 1, Quantity = 50, CreatedDate = seedDate },
                new Inventory { Id = 2, ProductId = 2, Quantity = 30, CreatedDate = seedDate },
                new Inventory { Id = 3, ProductId = 3, Quantity = 15, CreatedDate = seedDate },
                new Inventory { Id = 4, ProductId = 4, Quantity = 100, CreatedDate = seedDate },
                new Inventory { Id = 5, ProductId = 5, Quantity = 75, CreatedDate = seedDate }
            );
        }
    }
}