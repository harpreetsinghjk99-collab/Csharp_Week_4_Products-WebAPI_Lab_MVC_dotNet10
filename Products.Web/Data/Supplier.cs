using System.ComponentModel.DataAnnotations;

namespace Products.Web.Data;

public class Supplier
{
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "Supplier name is required.")]
    [MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ContactEmail { get; set; }

    // Navigation property: One supplier has many products
    public List<Product> Products { get; set; } = new();
}
