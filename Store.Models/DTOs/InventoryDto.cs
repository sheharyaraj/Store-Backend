namespace Store.Models.DTOs
{
    public class InventoryCreateDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int? SaleId { get; set; }
    }

    public class InventoryUpdateDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class InventoryResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSKU { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? SaleId { get; set; }
    }
}