using Microsoft.AspNetCore.Mvc;
using Store.Business.Interface;
using Store.Models.DTOs;

namespace Store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LineItemsController : ControllerBase
    {
        private readonly ILineItemService _lineItemService;

        public LineItemsController(ILineItemService lineItemService)
        {
            _lineItemService = lineItemService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LineItemResponseDto>>> GetAll()
        {
            try
            {
                var lineItems = await _lineItemService.GetAllAsync();
                return Ok(lineItems);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LineItemResponseDto>> GetById(int id)
        {
            try
            {
                var lineItem = await _lineItemService.GetByIdAsync(id);
                if (lineItem == null)
                    return NotFound($"LineItem with ID {id} not found.");

                return Ok(lineItem);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<LineItemResponseDto>> Create([FromBody] LineItemCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var lineItem = await _lineItemService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = lineItem.Id }, lineItem);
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
        public async Task<ActionResult<LineItemResponseDto>> Update(int id, [FromBody] LineItemUpdateDto updateDto)
        {
            try
            {
                if (id != updateDto.Id)
                    return BadRequest("ID in URL does not match ID in request body.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var lineItem = await _lineItemService.UpdateAsync(updateDto);
                return Ok(lineItem);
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
                var result = await _lineItemService.DeleteAsync(id);
                if (!result)
                    return NotFound($"LineItem with ID {id} not found.");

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
                var exists = await _lineItemService.ExistsAsync(id);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}