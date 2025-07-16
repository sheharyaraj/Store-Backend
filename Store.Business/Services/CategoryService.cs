using Microsoft.EntityFrameworkCore;
using Store.Business.Interface;
using Store.Models.Database;
using Store.Models.DTOs;
using Store.Models.Models;

namespace Store.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly StoreDbContext _context;

        public CategoryService(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
            return await _context.Categories
                .Include(c => c.LineItem)
                .Include(c => c.Products)
                .Where(c => c.IsActive)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    LineItemId = c.LineItemId,
                    LineItemName = c.LineItem.Name,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate,
                    ProductCount = c.Products.Count(p => p.IsActive)
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<CategoryResponseDto>> GetByLineItemIdAsync(int lineItemId)
        {
            return await _context.Categories
                .Include(c => c.LineItem)
                .Include(c => c.Products)
                .Where(c => c.LineItemId == lineItemId && c.IsActive)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    LineItemId = c.LineItemId,
                    LineItemName = c.LineItem.Name,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate,
                    ProductCount = c.Products.Count(p => p.IsActive)
                })
                .ToListAsync();
        }

        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.LineItem)
                .Include(c => c.Products)
                .Where(c => c.Id == id)
                .Select(c => new CategoryResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    LineItemId = c.LineItemId,
                    LineItemName = c.LineItem.Name,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate,
                    ProductCount = c.Products.Count(p => p.IsActive)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto createDto)
        {
            // Validate LineItem exists
            var lineItemExists = await _context.LineItems.AnyAsync(l => l.Id == createDto.LineItemId && l.IsActive);
            if (!lineItemExists)
                throw new ArgumentException($"LineItem with ID {createDto.LineItemId} not found or inactive.");

            var category = new Category
            {
                Name = createDto.Name,
                Description = createDto.Description,
                LineItemId = createDto.LineItemId,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var lineItem = await _context.LineItems.FindAsync(createDto.LineItemId);

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                LineItemId = category.LineItemId,
                LineItemName = lineItem?.Name ?? "",
                IsActive = category.IsActive,
                CreatedDate = category.CreatedDate,
                ProductCount = 0
            };
        }

        public async Task<CategoryResponseDto> UpdateAsync(CategoryUpdateDto updateDto)
        {
            var category = await _context.Categories.Include(c => c.LineItem).FirstOrDefaultAsync(c => c.Id == updateDto.Id);
            if (category == null)
                throw new ArgumentException($"Category with ID {updateDto.Id} not found.");

            // Validate LineItem exists if changed
            if (category.LineItemId != updateDto.LineItemId)
            {
                var lineItemExists = await _context.LineItems.AnyAsync(l => l.Id == updateDto.LineItemId && l.IsActive);
                if (!lineItemExists)
                    throw new ArgumentException($"LineItem with ID {updateDto.LineItemId} not found or inactive.");
            }

            category.Name = updateDto.Name;
            category.Description = updateDto.Description;
            category.LineItemId = updateDto.LineItemId;
            category.IsActive = updateDto.IsActive;

            await _context.SaveChangesAsync();

            var productCount = await _context.Products.CountAsync(p => p.CategoryId == category.Id && p.IsActive);

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                LineItemId = category.LineItemId,
                LineItemName = category.LineItem.Name,
                IsActive = category.IsActive,
                CreatedDate = category.CreatedDate,
                ProductCount = productCount
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return false;

            // Soft delete
            category.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id && c.IsActive);
        }
    }
}