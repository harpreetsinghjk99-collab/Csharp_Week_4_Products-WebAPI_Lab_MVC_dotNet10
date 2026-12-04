using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Products.Web.Data;

public class Product
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    [Range(0, 10000, ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }

    // Foreign key to Supplier
    [Display(Name = "Supplier")]
    public int SupplierId { get; set; }

    // Navigation property: Each product belongs to one supplier
    public Supplier? Supplier { get; set; }
}
