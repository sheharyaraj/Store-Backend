using Store.Models.Models;
using Store.Models.DTOs;

namespace Store.Business.Interface
{
    public interface ISaleService
    {
        Task<IEnumerable<SaleResponseDto>> GetAllAsync();
        Task<IEnumerable<SaleResponseDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<SaleResponseDto>> GetByCustomerNameAsync(string customerName);
        Task<SaleResponseDto?> GetByIdAsync(int id);
        Task<SaleResponseDto?> GetBySaleNumberAsync(string saleNumber);
        Task<SaleResponseDto> CreateAsync(SaleCreateDto createDto);
        Task<SaleResponseDto> UpdateAsync(SaleUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<decimal> GetTotalSalesAmountAsync();
        Task<decimal> GetTotalSalesAmountByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}