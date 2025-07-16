using Microsoft.EntityFrameworkCore;
using Store.Business.Interface;
using Store.Models.Database;
using Store.Models.DTOs;
using Store.Models.Models;

namespace Store.Business.Services
{
    public class SaleDetailService : ISaleDetailService
    {
        private readonly StoreDbContext _context;

        public SaleDetailService(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SaleDetailResponseDto>> GetAllAsync()
        {
            return await _context.SaleDetails
                .Include(sd => sd.Sale)
                .Include(sd => sd.Product)
                .Where(sd => sd.IsActive)
                .Select(sd => new SaleDetailResponseDto
                {
                    Id = sd.Id,
                    SaleId = sd.SaleId,
                    SaleNumber = sd.Sale.SaleNumber,
                    ProductId = sd.ProductId,
                    ProductName = sd.Product.Name,
                    ProductSKU = sd.Product.SKU ?? "",
                    Quantity = sd.Quantity,
                    UnitPrice = sd.UnitPrice,
                    TotalPrice = sd.TotalPrice,
                    IsActive = sd.IsActive,
                    CreatedDate = sd.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<SaleDetailResponseDto>> GetBySaleIdAsync(int saleId)
        {
            return await _context.SaleDetails
                .Include(sd => sd.Sale)
                .Include(sd => sd.Product)
                .Where(sd => sd.SaleId == saleId && sd.IsActive)
                .Select(sd => new SaleDetailResponseDto
                {
                    Id = sd.Id,
                    SaleId = sd.SaleId,
                    SaleNumber = sd.Sale.SaleNumber,
                    ProductId = sd.ProductId,
                    ProductName = sd.Product.Name,
                    ProductSKU = sd.Product.SKU ?? "",
                    Quantity = sd.Quantity,
                    UnitPrice = sd.UnitPrice,
                    TotalPrice = sd.TotalPrice,
                    IsActive = sd.IsActive,
                    CreatedDate = sd.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<SaleDetailResponseDto>> GetByProductIdAsync(int productId)
        {
            return await _context.SaleDetails
                .Include(sd => sd.Sale)
                .Include(sd => sd.Product)
                .Where(sd => sd.ProductId == productId && sd.IsActive)
                .Select(sd => new SaleDetailResponseDto
                {
                    Id = sd.Id,
                    SaleId = sd.SaleId,
                    SaleNumber = sd.Sale.SaleNumber,
                    ProductId = sd.ProductId,
                    ProductName = sd.Product.Name,
                    ProductSKU = sd.Product.SKU ?? "",
                    Quantity = sd.Quantity,
                    UnitPrice = sd.UnitPrice,
                    TotalPrice = sd.TotalPrice,
                    IsActive = sd.IsActive,
                    CreatedDate = sd.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<SaleDetailResponseDto?> GetByIdAsync(int id)
        {
            return await _context.SaleDetails
                .Include(sd => sd.Sale)
                .Include(sd => sd.Product)
                .Where(sd => sd.Id == id)
                .Select(sd => new SaleDetailResponseDto
                {
                    Id = sd.Id,
                    SaleId = sd.SaleId,
                    SaleNumber = sd.Sale.SaleNumber,
                    ProductId = sd.ProductId,
                    ProductName = sd.Product.Name,
                    ProductSKU = sd.Product.SKU ?? "",
                    Quantity = sd.Quantity,
                    UnitPrice = sd.UnitPrice,
                    TotalPrice = sd.TotalPrice,
                    IsActive = sd.IsActive,
                    CreatedDate = sd.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<SaleDetailResponseDto> CreateAsync(SaleDetailCreateDto createDto)
        {
            // Validate Sale exists
            var saleExists = await _context.Sales.AnyAsync(s => s.Id == createDto.SaleId && s.IsActive);
            if (!saleExists)
                throw new ArgumentException($"Sale with ID {createDto.SaleId} not found or inactive.");

            // Validate Product exists
            var productExists = await _context.Products.AnyAsync(p => p.Id == createDto.ProductId && p.IsActive);
            if (!productExists)
                throw new ArgumentException($"Product with ID {createDto.ProductId} not found or inactive.");

            var saleDetail = new SaleDetail
            {
                SaleId = createDto.SaleId,
                ProductId = createDto.ProductId,
                Quantity = createDto.Quantity,
                UnitPrice = createDto.UnitPrice,
                TotalPrice = createDto.TotalPrice,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.SaleDetails.Add(saleDetail);
            await _context.SaveChangesAsync();

            var sale = await _context.Sales.FindAsync(createDto.SaleId);
            var product = await _context.Products.FindAsync(createDto.ProductId);

            return new SaleDetailResponseDto
            {
                Id = saleDetail.Id,
                SaleId = saleDetail.SaleId,
                SaleNumber = sale?.SaleNumber ?? "",
                ProductId = saleDetail.ProductId,
                ProductName = product?.Name ?? "",
                ProductSKU = product?.SKU ?? "",
                Quantity = saleDetail.Quantity,
                UnitPrice = saleDetail.UnitPrice,
                TotalPrice = saleDetail.TotalPrice,
                IsActive = saleDetail.IsActive,
                CreatedDate = saleDetail.CreatedDate
            };
        }

        public async Task<SaleDetailResponseDto> UpdateAsync(SaleDetailUpdateDto updateDto)
        {
            var saleDetail = await _context.SaleDetails
                .Include(sd => sd.Sale)
                .Include(sd => sd.Product)
                .FirstOrDefaultAsync(sd => sd.Id == updateDto.Id);

            if (saleDetail == null)
                throw new ArgumentException($"SaleDetail with ID {updateDto.Id} not found.");

            // Validate Sale exists if changed
            if (saleDetail.SaleId != updateDto.SaleId)
            {
                var saleExists = await _context.Sales.AnyAsync(s => s.Id == updateDto.SaleId && s.IsActive);
                if (!saleExists)
                    throw new ArgumentException($"Sale with ID {updateDto.SaleId} not found or inactive.");
            }

            // Validate Product exists if changed
            if (saleDetail.ProductId != updateDto.ProductId)
            {
                var productExists = await _context.Products.AnyAsync(p => p.Id == updateDto.ProductId && p.IsActive);
                if (!productExists)
                    throw new ArgumentException($"Product with ID {updateDto.ProductId} not found or inactive.");
            }

            saleDetail.SaleId = updateDto.SaleId;
            saleDetail.ProductId = updateDto.ProductId;
            saleDetail.Quantity = updateDto.Quantity;
            saleDetail.UnitPrice = updateDto.UnitPrice;
            saleDetail.TotalPrice = updateDto.TotalPrice;
            saleDetail.IsActive = updateDto.IsActive;

            await _context.SaveChangesAsync();

            return new SaleDetailResponseDto
            {
                Id = saleDetail.Id,
                SaleId = saleDetail.SaleId,
                SaleNumber = saleDetail.Sale.SaleNumber,
                ProductId = saleDetail.ProductId,
                ProductName = saleDetail.Product.Name,
                ProductSKU = saleDetail.Product.SKU ?? "",
                Quantity = saleDetail.Quantity,
                UnitPrice = saleDetail.UnitPrice,
                TotalPrice = saleDetail.TotalPrice,
                IsActive = saleDetail.IsActive,
                CreatedDate = saleDetail.CreatedDate
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var saleDetail = await _context.SaleDetails.FindAsync(id);
            if (saleDetail == null)
                return false;

            // Soft delete
            saleDetail.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.SaleDetails.AnyAsync(sd => sd.Id == id && sd.IsActive);
        }

        public async Task<int> GetTotalQuantitySoldByProductIdAsync(int productId)
        {
            return await _context.SaleDetails
                .Where(sd => sd.ProductId == productId && sd.IsActive)
                .SumAsync(sd => sd.Quantity);
        }

        public async Task<decimal> GetTotalSalesAmountByProductIdAsync(int productId)
        {
            return await _context.SaleDetails
                .Where(sd => sd.ProductId == productId && sd.IsActive)
                .SumAsync(sd => sd.TotalPrice);
        }
    }
}