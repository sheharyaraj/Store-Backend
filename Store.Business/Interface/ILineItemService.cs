using Store.Models.Models;
using Store.Models.DTOs;

namespace Store.Business.Interface
{
    public interface ILineItemService
    {
        Task<IEnumerable<LineItemResponseDto>> GetAllAsync();
        Task<LineItemResponseDto?> GetByIdAsync(int id);
        Task<LineItemResponseDto> CreateAsync(LineItemCreateDto createDto);
        Task<LineItemResponseDto> UpdateAsync(LineItemUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}