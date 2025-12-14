using Microsoft.EntityFrameworkCore;
using WebAPI.Domain;

namespace WebAPI.EFCore;

public class ProductsContext : DbContext
{
    public DbSet<Product> Products { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer($"Server=sql;Database=ProductDb;User Id=sa;Password=Password123!@#;TrustServerCertificate=true;");
}