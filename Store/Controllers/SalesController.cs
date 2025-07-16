using Microsoft.AspNetCore.Mvc;
using Store.Business.Interface;
using Store.Models.DTOs;

namespace Store.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleResponseDto>>> GetAll()
        {
            try
            {
                var sales = await _saleService.GetAllAsync();
                return Ok(sales);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SaleResponseDto>> GetById(int id)
        {
            try
            {
                var sale = await _saleService.GetByIdAsync(id);
                if (sale == null)
                    return NotFound($"Sale with ID {id} not found.");

                return Ok(sale);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("bysalenumber/{saleNumber}")]
        public async Task<ActionResult<SaleResponseDto>> GetBySaleNumber(string saleNumber)
        {
            try
            {
                var sale = await _saleService.GetBySaleNumberAsync(saleNumber);
                if (sale == null)
                    return NotFound($"Sale with number '{saleNumber}' not found.");

                return Ok(sale);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("bydaterange")]
        public async Task<ActionResult<IEnumerable<SaleResponseDto>>> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var sales = await _saleService.GetByDateRangeAsync(startDate, endDate);
                return Ok(sales);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("bycustomer/{customerName}")]
        public async Task<ActionResult<IEnumerable<SaleResponseDto>>> GetByCustomerName(string customerName)
        {
            try
            {
                var sales = await _saleService.GetByCustomerNameAsync(customerName);
                return Ok(sales);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("totalsales")]
        public async Task<ActionResult<decimal>> GetTotalSalesAmount()
        {
            try
            {
                var totalAmount = await _saleService.GetTotalSalesAmountAsync();
                return Ok(totalAmount);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("totalsales/bydaterange")]
        public async Task<ActionResult<decimal>> GetTotalSalesAmountByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var totalAmount = await _saleService.GetTotalSalesAmountByDateRangeAsync(startDate, endDate);
                return Ok(totalAmount);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<SaleResponseDto>> Create([FromBody] SaleCreateDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var sale = await _saleService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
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
        public async Task<ActionResult<SaleResponseDto>> Update(int id, [FromBody] SaleUpdateDto updateDto)
        {
            try
            {
                if (id != updateDto.Id)
                    return BadRequest("ID in URL does not match ID in request body.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var sale = await _saleService.UpdateAsync(updateDto);
                return Ok(sale);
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
                var result = await _saleService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Sale with ID {id} not found.");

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
                var exists = await _saleService.ExistsAsync(id);
                return Ok(exists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}