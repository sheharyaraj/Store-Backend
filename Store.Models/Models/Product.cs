using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal CostPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal RetailPrice { get; set; }

        [Required]
        public int Inventory { get; set; } = 0;

        [StringLength(50)]
        public string? SKU { get; set; }

        [Required]
        [ForeignKey("LineItem")]
        public int LineItemId { get; set; }

        [ForeignKey("Category")]
        public int? CategoryId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual LineItem LineItem { get; set; } = null!;
        public virtual Category? Category { get; set; }
        public virtual ICollection<Inventory> InventoryRecords { get; set; } = new List<Inventory>();
        public virtual ICollection<SaleDetail> SaleDetails { get; set; } = new List<SaleDetail>();
    }
}