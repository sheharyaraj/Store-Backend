using Microsoft.EntityFrameworkCore;
using Store.Business.Interface;
using Store.Models.Database;
using Store.Models.DTOs;
using Store.Models.Models;

namespace Store.Business.Services
{
    public class SaleService : ISaleService
    {
        private readonly StoreDbContext _context;

        public SaleService(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SaleResponseDto>> GetAllAsync()
        {
            return await _context.Sales
                .Include(s => s.SaleDetails)
                    .ThenInclude(sd => sd.Product)
                .Where(s => s.IsActive)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    SaleNumber = s.SaleNumber,
                    TotalAmount = s.TotalAmount,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    IsActive = s.IsActive,
                    CreatedDate = s.CreatedDate,
                    TotalItems = s.SaleDetails.Sum(sd => sd.Quantity),
                    SaleDetails = s.SaleDetails.Select(sd => new SaleDetailResponseDto
                    {
                        Id = sd.Id,
                        SaleId = sd.SaleId,
                        SaleNumber = s.SaleNumber,
                        ProductId = sd.ProductId,
                        ProductName = sd.Product.Name,
                        ProductSKU = sd.Product.SKU ?? "",
                        Quantity = sd.Quantity,
                        UnitPrice = sd.UnitPrice,
                        TotalPrice = sd.TotalPrice,
                        IsActive = sd.IsActive,
                        CreatedDate = sd.CreatedDate
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<SaleResponseDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Sales
                .Include(s => s.SaleDetails)
                    .ThenInclude(sd => sd.Product)
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate && s.IsActive)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    SaleNumber = s.SaleNumber,
                    TotalAmount = s.TotalAmount,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    IsActive = s.IsActive,
                    CreatedDate = s.CreatedDate,
                    TotalItems = s.SaleDetails.Sum(sd => sd.Quantity),
                    SaleDetails = s.SaleDetails.Select(sd => new SaleDetailResponseDto
                    {
                        Id = sd.Id,
                        SaleId = sd.SaleId,
                        SaleNumber = s.SaleNumber,
                        ProductId = sd.ProductId,
                        ProductName = sd.Product.Name,
                        ProductSKU = sd.Product.SKU ?? "",
                        Quantity = sd.Quantity,
                        UnitPrice = sd.UnitPrice,
                        TotalPrice = sd.TotalPrice,
                        IsActive = sd.IsActive,
                        CreatedDate = sd.CreatedDate
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<SaleResponseDto>> GetByCustomerNameAsync(string customerName)
        {
            return await _context.Sales
                .Include(s => s.SaleDetails)
                    .ThenInclude(sd => sd.Product)
                .Where(s => s.CustomerName != null && s.CustomerName.Contains(customerName) && s.IsActive)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    SaleNumber = s.SaleNumber,
                    TotalAmount = s.TotalAmount,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    IsActive = s.IsActive,
                    CreatedDate = s.CreatedDate,
                    TotalItems = s.SaleDetails.Sum(sd => sd.Quantity),
                    SaleDetails = s.SaleDetails.Select(sd => new SaleDetailResponseDto
                    {
                        Id = sd.Id,
                        SaleId = sd.SaleId,
                        SaleNumber = s.SaleNumber,
                        ProductId = sd.ProductId,
                        ProductName = sd.Product.Name,
                        ProductSKU = sd.Product.SKU ?? "",
                        Quantity = sd.Quantity,
                        UnitPrice = sd.UnitPrice,
                        TotalPrice = sd.TotalPrice,
                        IsActive = sd.IsActive,
                        CreatedDate = sd.CreatedDate
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<SaleResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Sales
                .Include(s => s.SaleDetails)
                    .ThenInclude(sd => sd.Product)
                .Where(s => s.Id == id)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    SaleNumber = s.SaleNumber,
                    TotalAmount = s.TotalAmount,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    IsActive = s.IsActive,
                    CreatedDate = s.CreatedDate,
                    TotalItems = s.SaleDetails.Sum(sd => sd.Quantity),
                    SaleDetails = s.SaleDetails.Select(sd => new SaleDetailResponseDto
                    {
                        Id = sd.Id,
                        SaleId = sd.SaleId,
                        SaleNumber = s.SaleNumber,
                        ProductId = sd.ProductId,
                        ProductName = sd.Product.Name,
                        ProductSKU = sd.Product.SKU ?? "",
                        Quantity = sd.Quantity,
                        UnitPrice = sd.UnitPrice,
                        TotalPrice = sd.TotalPrice,
                        IsActive = sd.IsActive,
                        CreatedDate = sd.CreatedDate
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<SaleResponseDto?> GetBySaleNumberAsync(string saleNumber)
        {
            return await _context.Sales
                .Include(s => s.SaleDetails)
                    .ThenInclude(sd => sd.Product)
                .Where(s => s.SaleNumber == saleNumber && s.IsActive)
                .Select(s => new SaleResponseDto
                {
                    Id = s.Id,
                    SaleNumber = s.SaleNumber,
                    TotalAmount = s.TotalAmount,
                    SaleDate = s.SaleDate,
                    CustomerName = s.CustomerName,
                    IsActive = s.IsActive,
                    CreatedDate = s.CreatedDate,
                    TotalItems = s.SaleDetails.Sum(sd => sd.Quantity),
                    SaleDetails = s.SaleDetails.Select(sd => new SaleDetailResponseDto
                    {
                        Id = sd.Id,
                        SaleId = sd.SaleId,
                        SaleNumber = s.SaleNumber,
                        ProductId = sd.ProductId,
                        ProductName = sd.Product.Name,
                        ProductSKU = sd.Product.SKU ?? "",
                        Quantity = sd.Quantity,
                        UnitPrice = sd.UnitPrice,
                        TotalPrice = sd.TotalPrice,
                        IsActive = sd.IsActive,
                        CreatedDate = sd.CreatedDate
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<SaleResponseDto> CreateAsync(SaleCreateDto createDto)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Validate sale number uniqueness
                    var saleNumberExists = await _context.Sales.AnyAsync(s => s.SaleNumber == createDto.SaleNumber && s.IsActive);
                    if (saleNumberExists)
                        throw new ArgumentException($"Sale with number '{createDto.SaleNumber}' already exists.");

                    // Validate all products exist and have sufficient inventory
                    foreach (var detail in createDto.SaleDetails)
                    {
                        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == detail.ProductId && p.IsActive);
                        if (product == null)
                            throw new ArgumentException($"Product with ID {detail.ProductId} not found or inactive.");
                        
                        if (product.Inventory < detail.Quantity)
                            throw new ArgumentException($"Insufficient inventory for product '{product.Name}'. Available: {product.Inventory}, Requested: {detail.Quantity}");
                    }

                    var sale = new Sale
                    {
                        SaleNumber = createDto.SaleNumber,
                        TotalAmount = createDto.TotalAmount,
                        SaleDate = createDto.SaleDate,
                        CustomerName = createDto.CustomerName,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow
                    };

                    _context.Sales.Add(sale);
                    await _context.SaveChangesAsync();

                    // Add sale details and update product inventory
                    var saleDetails = new List<SaleDetail>();
                    foreach (var detailDto in createDto.SaleDetails)
                    {
                        var saleDetail = new SaleDetail
                        {
                            SaleId = sale.Id,
                            ProductId = detailDto.ProductId,
                            Quantity = detailDto.Quantity,
                            UnitPrice = detailDto.UnitPrice,
                            TotalPrice = detailDto.TotalPrice,
                            IsActive = true,
                            CreatedDate = DateTime.UtcNow
                        };
                        saleDetails.Add(saleDetail);

                        // Reduce product inventory and create negative inventory record
                        var product = await _context.Products.FindAsync(detailDto.ProductId);
                        if (product != null)
                        {
                            product.Inventory -= detailDto.Quantity;

                            // Create negative inventory record for stock out
                            var inventoryOut = new Inventory
                            {
                                ProductId = product.Id,
                                Quantity = -detailDto.Quantity,
                                CreatedDate = DateTime.UtcNow,
                                SaleId = sale.Id
                            };
                            _context.Inventories.Add(inventoryOut);
                        }
                    }

                    _context.SaleDetails.AddRange(saleDetails);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    // Return the created sale with details
                    return await GetByIdAsync(sale.Id) ?? throw new InvalidOperationException("Failed to retrieve created sale.");
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<SaleResponseDto> UpdateAsync(SaleUpdateDto updateDto)
        {
            var sale = await _context.Sales.FirstOrDefaultAsync(s => s.Id == updateDto.Id);

            if (sale == null)
                throw new ArgumentException($"Sale with ID {updateDto.Id} not found.");

            // Validate sale number uniqueness if changed
            if (sale.SaleNumber != updateDto.SaleNumber)
            {
                var saleNumberExists = await _context.Sales.AnyAsync(s => s.SaleNumber == updateDto.SaleNumber && s.Id != updateDto.Id && s.IsActive);
                if (saleNumberExists)
                    throw new ArgumentException($"Sale with number '{updateDto.SaleNumber}' already exists.");
            }

            sale.SaleNumber = updateDto.SaleNumber;
            sale.TotalAmount = updateDto.TotalAmount;
            sale.SaleDate = updateDto.SaleDate;
            sale.CustomerName = updateDto.CustomerName;
            sale.IsActive = updateDto.IsActive;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(sale.Id) ?? throw new InvalidOperationException("Failed to retrieve updated sale.");
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            if (sale == null)
                return false;

            // Soft delete
            sale.IsActive = false;
            
            // Also soft delete associated sale details
            var saleDetails = await _context.SaleDetails.Where(sd => sd.SaleId == id).ToListAsync();
            foreach (var detail in saleDetails)
            {
                detail.IsActive = false;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Sales.AnyAsync(s => s.Id == id && s.IsActive);
        }

        public async Task<decimal> GetTotalSalesAmountAsync()
        {
            return await _context.Sales
                .Where(s => s.IsActive)
                .SumAsync(s => s.TotalAmount);
        }

        public async Task<decimal> GetTotalSalesAmountByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Sales
                .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate && s.IsActive)
                .SumAsync(s => s.TotalAmount);
        }
    }
}