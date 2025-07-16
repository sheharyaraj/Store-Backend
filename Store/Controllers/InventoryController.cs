using Microsoft.AspNetCore.Mvc;
using Store.Business.Interface;
using Store.Models.DTOs;

namespace Store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryResponseDto>>> GetAll()
        {
            try
            {
                var inventories = await _inventoryService.GetAllAsync();
                return Ok(inventories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryResponseDto>> GetById(int id)
        {
            try
            {
                var inventory = await _inventoryService.GetByIdAsync(id);
                if (inventory == null)
                    return NotFound($"Inventory with ID {id} not found.");

                return Ok(inventory);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("byproduct/{productId}")]
        public async Task<ActionResult<IEnumerable<InventoryResponseDto>>> GetByProductId(int productId)
        {
            try
            {
                var inventories = await _inventoryService.GetByProductIdAsync(productId);
                return Ok(inventories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("totalquantity/{productId}")]
        public async Task<ActionResult<int>> GetTotalQuantityByProductId(int productId)
        {
            try
            {
                var totalQuantity = await _inventoryService.GetTotalQuantityByProductIdAsync(productId);
                return Ok(totalQuantity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<InventoryResponseDto>> Create([FromBody] InventoryCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var inventory = await _inventoryService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = inventory.Id }, inventory);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InventoryResponseDto>> Update(int id, [FromBody] InventoryUpdateDto updateDto)
        {
            try
            {
                if (id != updateDto.Id)
                    return BadRequest("ID in URL does not match ID in request body.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var inventory = await _inventoryService.UpdateAsync(updateDto);
                return Ok(inventory);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _inventoryService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Inventory with ID {id} not found.");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}/exists")]
        public async Task<ActionResult<bool>> Exists(int id)
        {
            try
            {
                var exists = await _inventoryService.ExistsAsync(id);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}