using Store.Models.Models;
using Store.Models.DTOs;

namespace Store.Business.Interface
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();
        Task<IEnumerable<CategoryResponseDto>> GetByLineItemIdAsync(int lineItemId);
        Task<CategoryResponseDto?> GetByIdAsync(int id);
        Task<CategoryResponseDto> CreateAsync(CategoryCreateDto createDto);
        Task<CategoryResponseDto> UpdateAsync(CategoryUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}