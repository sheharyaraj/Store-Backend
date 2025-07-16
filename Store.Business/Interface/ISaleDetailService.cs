using Store.Models.Models;
using Store.Models.DTOs;

namespace Store.Business.Interface
{
    public interface ISaleDetailService
    {
        Task<IEnumerable<SaleDetailResponseDto>> GetAllAsync();
        Task<IEnumerable<SaleDetailResponseDto>> GetBySaleIdAsync(int saleId);
        Task<IEnumerable<SaleDetailResponseDto>> GetByProductIdAsync(int productId);
        Task<SaleDetailResponseDto?> GetByIdAsync(int id);
        Task<SaleDetailResponseDto> CreateAsync(SaleDetailCreateDto createDto);
        Task<SaleDetailResponseDto> UpdateAsync(SaleDetailUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalQuantitySoldByProductIdAsync(int productId);
        Task<decimal> GetTotalSalesAmountByProductIdAsync(int productId);
    }
}