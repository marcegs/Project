using Microsoft.EntityFrameworkCore;
using WebAPI.Domain;
using WebAPI.EFCore;

namespace WebAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ProductsContext _context;

    public ProductRepository(ProductsContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        var productToUpdate = await _context.Products.FindAsync(product.Id);
        productToUpdate!.Name = product.Name;
        productToUpdate.Description = product.Description;
        productToUpdate.Stock = product.Stock;
        _context.Products.Update(productToUpdate);
        await _context.SaveChangesAsync();
        return productToUpdate;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}
