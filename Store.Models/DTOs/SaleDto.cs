namespace Store.Models.DTOs
{
    public class SaleCreateDto
    {
        public string SaleNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;
        public string? CustomerName { get; set; }
        public List<SaleDetailCreateDto> SaleDetails { get; set; } = new List<SaleDetailCreateDto>();
    }

    public class SaleUpdateDto
    {
        public int Id { get; set; }
        public string SaleNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime SaleDate { get; set; }
        public string? CustomerName { get; set; }
        public bool IsActive { get; set; }
    }

    public class SaleResponseDto
    {
        public int Id { get; set; }
        public string SaleNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime SaleDate { get; set; }
        public string? CustomerName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int TotalItems { get; set; }
        public List<SaleDetailResponseDto> SaleDetails { get; set; } = new List<SaleDetailResponseDto>();
    }
}