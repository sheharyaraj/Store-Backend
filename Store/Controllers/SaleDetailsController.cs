using Microsoft.AspNetCore.Mvc;
using Store.Business.Interface;
using Store.Models.DTOs;

namespace Store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SaleDetailsController : ControllerBase
    {
        private readonly ISaleDetailService _saleDetailService;

        public SaleDetailsController(ISaleDetailService saleDetailService)
        {
            _saleDetailService = saleDetailService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleDetailResponseDto>>> GetAll()
        {
            try
            {
                var saleDetails = await _saleDetailService.GetAllAsync();
                return Ok(saleDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SaleDetailResponseDto>> GetById(int id)
        {
            try
            {
                var saleDetail = await _saleDetailService.GetByIdAsync(id);
                if (saleDetail == null)
                    return NotFound($"SaleDetail with ID {id} not found.");

                return Ok(saleDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("bysale/{saleId}")]
        public async Task<ActionResult<IEnumerable<SaleDetailResponseDto>>> GetBySaleId(int saleId)
        {
            try
            {
                var saleDetails = await _saleDetailService.GetBySaleIdAsync(saleId);
                return Ok(saleDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("byproduct/{productId}")]
        public async Task<ActionResult<IEnumerable<SaleDetailResponseDto>>> GetByProductId(int productId)
        {
            try
            {
                var saleDetails = await _saleDetailService.GetByProductIdAsync(productId);
                return Ok(saleDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("totalquantitysold/{productId}")]
        public async Task<ActionResult<int>> GetTotalQuantitySoldByProductId(int productId)
        {
            try
            {
                var totalQuantity = await _saleDetailService.GetTotalQuantitySoldByProductIdAsync(productId);
                return Ok(totalQuantity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("totalsalesamount/{productId}")]
        public async Task<ActionResult<decimal>> GetTotalSalesAmountByProductId(int productId)
        {
            try
            {
                var totalAmount = await _saleDetailService.GetTotalSalesAmountByProductIdAsync(productId);
                return Ok(totalAmount);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<SaleDetailResponseDto>> Create([FromBody] SaleDetailCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var saleDetail = await _saleDetailService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = saleDetail.Id }, saleDetail);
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
        public async Task<ActionResult<SaleDetailResponseDto>> Update(int id, [FromBody] SaleDetailUpdateDto updateDto)
        {
            try
            {
                if (id != updateDto.Id)
                    return BadRequest("ID in URL does not match ID in request body.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var saleDetail = await _saleDetailService.UpdateAsync(updateDto);
                return Ok(saleDetail);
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
                var result = await _saleDetailService.DeleteAsync(id);
                if (!result)
                    return NotFound($"SaleDetail with ID {id} not found.");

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
                var exists = await _saleDetailService.ExistsAsync(id);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}