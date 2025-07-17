using Microsoft.EntityFrameworkCore;
using Store.Business.Interface;
using Store.Models.Database;
using Store.Models.DTOs;
using Store.Models.Models;

namespace Store.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly StoreDbContext _context;

        public ProductService(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.LineItem)
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CostPrice = p.CostPrice,
                    RetailPrice = p.RetailPrice,
                    Inventory = p.Inventory,
                    SKU = p.SKU,
                    LineItemId = p.LineItemId,
                    LineItemName = p.LineItem.Name,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    IsActive = p.IsActive,
                    CreatedDate = p.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductResponseDto>> GetByLineItemIdAsync(int lineItemId)
        {
            return await _context.Products
                .Include(p => p.LineItem)
                .Include(p => p.Category)
                .Where(p => p.LineItemId == lineItemId && p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CostPrice = p.CostPrice,
                    RetailPrice = p.RetailPrice,
                    Inventory = p.Inventory,
                    SKU = p.SKU,
                    LineItemId = p.LineItemId,
                    LineItemName = p.LineItem.Name,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    IsActive = p.IsActive,
                    CreatedDate = p.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductResponseDto>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Products
                .Include(p => p.LineItem)
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CostPrice = p.CostPrice,
                    RetailPrice = p.RetailPrice,
                    Inventory = p.Inventory,
                    SKU = p.SKU,
                    LineItemId = p.LineItemId,
                    LineItemName = p.LineItem.Name,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    IsActive = p.IsActive,
                    CreatedDate = p.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.LineItem)
                .Include(p => p.Category)
                .Where(p => p.Id == id)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CostPrice = p.CostPrice,
                    RetailPrice = p.RetailPrice,
                    Inventory = p.Inventory,
                    SKU = p.SKU,
                    LineItemId = p.LineItemId,
                    LineItemName = p.LineItem.Name,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    IsActive = p.IsActive,
                    CreatedDate = p.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProductResponseDto?> GetBySkuAsync(string sku)
        {
            return await _context.Products
                .Include(p => p.LineItem)
                .Include(p => p.Category)
                .Where(p => p.SKU == sku && p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CostPrice = p.CostPrice,
                    RetailPrice = p.RetailPrice,
                    Inventory = p.Inventory,
                    SKU = p.SKU,
                    LineItemId = p.LineItemId,
                    LineItemName = p.LineItem.Name,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    IsActive = p.IsActive,
                    CreatedDate = p.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProductResponseDto> CreateAsync(ProductCreateDto createDto)
        {
            // Validate LineItem exists
            var lineItemExists = await _context.LineItems.AnyAsync(l => l.Id == createDto.LineItemId && l.IsActive);
            if (!lineItemExists)
                throw new ArgumentException($"LineItem with ID {createDto.LineItemId} not found or inactive.");

            // Validate Category exists if provided
            if (createDto.CategoryId.HasValue)
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == createDto.CategoryId.Value && c.IsActive);
                if (!categoryExists)
                    throw new ArgumentException($"Category with ID {createDto.CategoryId} not found or inactive.");
            }

            // Validate SKU uniqueness if provided
            if (!string.IsNullOrEmpty(createDto.SKU))
            {
                var skuExists = await _context.Products.AnyAsync(p => p.SKU == createDto.SKU && p.IsActive);
                if (skuExists)
                    throw new ArgumentException($"Product with SKU '{createDto.SKU}' already exists.");
            }

            var product = new Product
            {
                Name = createDto.Name,
                Description = createDto.Description,
                CostPrice = createDto.CostPrice,
                RetailPrice = createDto.RetailPrice,
                Inventory = createDto.Inventory,
                SKU = createDto.SKU,
                LineItemId = createDto.LineItemId,
                CategoryId = createDto.CategoryId,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Create initial inventory record if inventory > 0
            if (createDto.Inventory > 0)
            {
                var initialInventory = new Inventory
                {
                    ProductId = product.Id,
                    Quantity = createDto.Inventory,
                    CreatedDate = DateTime.UtcNow
                };
                _context.Inventories.Add(initialInventory);
                await _context.SaveChangesAsync();
            }

            var lineItem = await _context.LineItems.FindAsync(createDto.LineItemId);
            var category = createDto.CategoryId.HasValue ? await _context.Categories.FindAsync(createDto.CategoryId.Value) : null;

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CostPrice = product.CostPrice,
                RetailPrice = product.RetailPrice,
                Inventory = product.Inventory,
                SKU = product.SKU,
                LineItemId = product.LineItemId,
                LineItemName = lineItem?.Name ?? "",
                CategoryId = product.CategoryId,
                CategoryName = category?.Name,
                IsActive = product.IsActive,
                CreatedDate = product.CreatedDate
            };
        }

        public async Task<ProductResponseDto> UpdateAsync(ProductUpdateDto updateDto)
        {
            var product = await _context.Products
                .Include(p => p.LineItem)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == updateDto.Id);

            if (product == null)
                throw new ArgumentException($"Product with ID {updateDto.Id} not found.");

            // Validate LineItem exists if changed
            if (product.LineItemId != updateDto.LineItemId)
            {
                var lineItemExists = await _context.LineItems.AnyAsync(l => l.Id == updateDto.LineItemId && l.IsActive);
                if (!lineItemExists)
                    throw new ArgumentException($"LineItem with ID {updateDto.LineItemId} not found or inactive.");
            }

            // Validate Category exists if provided and changed
            if (updateDto.CategoryId.HasValue && product.CategoryId != updateDto.CategoryId)
            {
                var categoryExists = await _context.Categories.AnyAsync(c => c.Id == updateDto.CategoryId.Value && c.IsActive);
                if (!categoryExists)
                    throw new ArgumentException($"Category with ID {updateDto.CategoryId} not found or inactive.");
            }

            // Validate SKU uniqueness if provided and changed
            if (!string.IsNullOrEmpty(updateDto.SKU) && product.SKU != updateDto.SKU)
            {
                var skuExists = await _context.Products.AnyAsync(p => p.SKU == updateDto.SKU && p.Id != updateDto.Id && p.IsActive);
                if (skuExists)
                    throw new ArgumentException($"Product with SKU '{updateDto.SKU}' already exists.");
            }

            product.Name = updateDto.Name;
            product.Description = updateDto.Description;
            product.CostPrice = updateDto.CostPrice;
            product.RetailPrice = updateDto.RetailPrice;
            product.Inventory = updateDto.Inventory;
            product.SKU = updateDto.SKU;
            product.LineItemId = updateDto.LineItemId;
            product.CategoryId = updateDto.CategoryId;
            product.IsActive = updateDto.IsActive;

            await _context.SaveChangesAsync();

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CostPrice = product.CostPrice,
                RetailPrice = product.RetailPrice,
                Inventory = product.Inventory,
                SKU = product.SKU,
                LineItemId = product.LineItemId,
                LineItemName = product.LineItem.Name,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name,
                IsActive = product.IsActive,
                CreatedDate = product.CreatedDate
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            // Soft delete
            product.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id && p.IsActive);
        }
    }
}