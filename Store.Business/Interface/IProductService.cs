using Store.Models.Models;
using Store.Models.DTOs;

namespace Store.Business.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
        Task<IEnumerable<ProductResponseDto>> GetByLineItemIdAsync(int lineItemId);
        Task<IEnumerable<ProductResponseDto>> GetByCategoryIdAsync(int categoryId);
        Task<ProductResponseDto?> GetByIdAsync(int id);
        Task<ProductResponseDto?> GetBySkuAsync(string sku);
        Task<ProductResponseDto> CreateAsync(ProductCreateDto createDto);
        Task<ProductResponseDto> UpdateAsync(ProductUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}