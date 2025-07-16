using Microsoft.EntityFrameworkCore;
using Store.Business.Interface;
using Store.Models.Database;
using Store.Models.DTOs;
using Store.Models.Models;

namespace Store.Business.Services
{
    public class LineItemService : ILineItemService
    {
        private readonly StoreDbContext _context;

        public LineItemService(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LineItemResponseDto>> GetAllAsync()
        {
            return await _context.LineItems
                .Include(l => l.Categories)
                .Include(l => l.Products)
                .Where(l => l.IsActive)
                .Select(l => new LineItemResponseDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Description = l.Description,
                    IsActive = l.IsActive,
                    CreatedDate = l.CreatedDate,
                    CategoryCount = l.Categories.Count(c => c.IsActive),
                    ProductCount = l.Products.Count(p => p.IsActive)
                })
                .ToListAsync();
        }

        public async Task<LineItemResponseDto?> GetByIdAsync(int id)
        {
            return await _context.LineItems
                .Include(l => l.Categories)
                .Include(l => l.Products)
                .Where(l => l.Id == id)
                .Select(l => new LineItemResponseDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Description = l.Description,
                    IsActive = l.IsActive,
                    CreatedDate = l.CreatedDate,
                    CategoryCount = l.Categories.Count(c => c.IsActive),
                    ProductCount = l.Products.Count(p => p.IsActive)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<LineItemResponseDto> CreateAsync(LineItemCreateDto createDto)
        {
            var lineItem = new LineItem
            {
                Name = createDto.Name,
                Description = createDto.Description,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.LineItems.Add(lineItem);
            await _context.SaveChangesAsync();

            return new LineItemResponseDto
            {
                Id = lineItem.Id,
                Name = lineItem.Name,
                Description = lineItem.Description,
                IsActive = lineItem.IsActive,
                CreatedDate = lineItem.CreatedDate,
                CategoryCount = 0,
                ProductCount = 0
            };
        }

        public async Task<LineItemResponseDto> UpdateAsync(LineItemUpdateDto updateDto)
        {
            var lineItem = await _context.LineItems.FindAsync(updateDto.Id);
            if (lineItem == null)
                throw new ArgumentException($"LineItem with ID {updateDto.Id} not found.");

            lineItem.Name = updateDto.Name;
            lineItem.Description = updateDto.Description;
            lineItem.IsActive = updateDto.IsActive;

            await _context.SaveChangesAsync();

            var categoryCount = await _context.Categories.CountAsync(c => c.LineItemId == lineItem.Id && c.IsActive);
            var productCount = await _context.Products.CountAsync(p => p.LineItemId == lineItem.Id && p.IsActive);

            return new LineItemResponseDto
            {
                Id = lineItem.Id,
                Name = lineItem.Name,
                Description = lineItem.Description,
                IsActive = lineItem.IsActive,
                CreatedDate = lineItem.CreatedDate,
                CategoryCount = categoryCount,
                ProductCount = productCount
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var lineItem = await _context.LineItems.FindAsync(id);
            if (lineItem == null)
                return false;

            // Soft delete
            lineItem.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.LineItems.AnyAsync(l => l.Id == id && l.IsActive);
        }
    }
}