namespace Store.Models.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal CostPrice { get; set; }
        public decimal RetailPrice { get; set; }
        public int Inventory { get; set; }
        public string? SKU { get; set; }
        public int LineItemId { get; set; }
        public int? CategoryId { get; set; }
    }

    public class ProductUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal CostPrice { get; set; }
        public decimal RetailPrice { get; set; }
        public int Inventory { get; set; }
        public string? SKU { get; set; }
        public int LineItemId { get; set; }
        public int? CategoryId { get; set; }
        public bool IsActive { get; set; }
    }

    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal CostPrice { get; set; }
        public decimal RetailPrice { get; set; }
        public int Inventory { get; set; }
        public decimal ProfitMargin => RetailPrice - CostPrice;
        public decimal ProfitPercentage => CostPrice > 0 ? ((RetailPrice - CostPrice) / CostPrice) * 100 : 0;
        public string? SKU { get; set; }
        public int LineItemId { get; set; }
        public string LineItemName { get; set; } = string.Empty;
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}