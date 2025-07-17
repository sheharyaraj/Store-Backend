using Microsoft.EntityFrameworkCore;
using Store.Business.Interface;
using Store.Models.Database;
using Store.Models.DTOs;
using Store.Models.Models;

namespace Store.Business.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly StoreDbContext _context;

        public InventoryService(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InventoryResponseDto>> GetAllAsync()
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Select(i => new InventoryResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU = i.Product.SKU ?? "",
                    Quantity = i.Quantity,
                    CreatedDate = i.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<InventoryResponseDto>> GetByProductIdAsync(int productId)
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Where(i => i.ProductId == productId)
                .Select(i => new InventoryResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU = i.Product.SKU ?? "",
                    Quantity = i.Quantity,
                    CreatedDate = i.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<InventoryResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Inventories
                .Include(i => i.Product)
                .Where(i => i.Id == id)
                .Select(i => new InventoryResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    ProductSKU = i.Product.SKU ?? "",
                    Quantity = i.Quantity,
                    CreatedDate = i.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<InventoryResponseDto> CreateAsync(InventoryCreateDto createDto)
        {
            // Validate Product exists
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == createDto.ProductId && p.IsActive);
            if (product == null)
                throw new ArgumentException($"Product with ID {createDto.ProductId} not found or inactive.");

            // Create inventory record (for tracking purposes)
            var inventory = new Inventory
            {
                ProductId = createDto.ProductId,
                Quantity = createDto.Quantity,
                CreatedDate = DateTime.UtcNow
            };

            // Update the product's current inventory
            product.Inventory += createDto.Quantity;

            _context.Inventories.Add(inventory);
            await _context.SaveChangesAsync();

            return new InventoryResponseDto
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                ProductName = product.Name,
                ProductSKU = product.SKU ?? "",
                Quantity = inventory.Quantity,
                CreatedDate = inventory.CreatedDate
            };
        }

        public async Task<InventoryResponseDto> UpdateAsync(InventoryUpdateDto updateDto)
        {
            var inventory = await _context.Inventories
                .Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.Id == updateDto.Id);

            if (inventory == null)
                throw new ArgumentException($"Inventory with ID {updateDto.Id} not found.");

            // Validate Product exists if changed
            if (inventory.ProductId != updateDto.ProductId)
            {
                var productExists = await _context.Products.AnyAsync(p => p.Id == updateDto.ProductId && p.IsActive);
                if (!productExists)
                    throw new ArgumentException($"Product with ID {updateDto.ProductId} not found or inactive.");
            }

            inventory.ProductId = updateDto.ProductId;
            inventory.Quantity = updateDto.Quantity;

            await _context.SaveChangesAsync();

            return new InventoryResponseDto
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                ProductName = inventory.Product.Name,
                ProductSKU = inventory.Product.SKU ?? "",
                Quantity = inventory.Quantity,
                CreatedDate = inventory.CreatedDate
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory == null)
                return false;

            _context.Inventories.Remove(inventory);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Inventories.AnyAsync(i => i.Id == id);
        }

        public async Task<int> GetTotalQuantityByProductIdAsync(int productId)
        {
            return await _context.Inventories
                .Where(i => i.ProductId == productId)
                .SumAsync(i => i.Quantity);
        }
    }
}