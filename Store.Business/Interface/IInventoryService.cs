using Store.Models.Models;
using Store.Models.DTOs;

namespace Store.Business.Interface
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryResponseDto>> GetAllAsync();
        Task<IEnumerable<InventoryResponseDto>> GetByProductIdAsync(int productId);
        Task<InventoryResponseDto?> GetByIdAsync(int id);
        Task<InventoryResponseDto> CreateAsync(InventoryCreateDto createDto);
        Task<InventoryResponseDto> UpdateAsync(InventoryUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetTotalQuantityByProductIdAsync(int productId);
    }
}