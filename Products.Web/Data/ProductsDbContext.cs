using Microsoft.EntityFrameworkCore;

namespace Products.Web.Data;

public class ProductsDbContext : DbContext
{
    public ProductsDbContext(DbContextOptions<ProductsDbContext> options) : base(options)
    {
    }

    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Supplier>()
            .HasMany(s => s.Products)
            .WithOne(p => p.Supplier)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { SupplierId = 1, Name = "NorthStar Electronics", ContactEmail = "orders@northstarelec.co.uk" },
            new Supplier { SupplierId = 2, Name = "Apex Office Supplies", ContactEmail = "sales@apexoffice.co.uk" },
            new Supplier { SupplierId = 3, Name = "GreenLine Hardware", ContactEmail = "support@greenlinehw.co.uk" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Name = "27-inch 4K IPS Monitor", Description = "USB-C ergonomic display", Price = 329.99m, StockQuantity = 18, SupplierId = 1 },
            new Product { ProductId = 2, Name = "Mechanical Keyboard", Description = "Backlit tactile switches", Price = 89.50m, StockQuantity = 42, SupplierId = 1 },
            new Product { ProductId = 3, Name = "Ergonomic Mesh Chair", Description = "Adjustable lumbar support", Price = 245.00m, StockQuantity = 12, SupplierId = 2 },
            new Product { ProductId = 4, Name = "Cordless Combi Drill", Description = "18V brushless motor with 2 batteries", Price = 139.00m, StockQuantity = 25, SupplierId = 3 }
        );
    }
}
