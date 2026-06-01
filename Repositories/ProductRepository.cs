using ECommerce.Entities;
using ECommerce.RepoInterface;
using ECommerce.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    public async Task AddProducts(Product products)
    {
        await _context.Products.AddAsync(products);
        await _context.SaveChangesAsync();
    }
    public async Task UpdateProduct(Product products)
    {
        var existProduct = await _context.Products.FirstOrDefaultAsync(x => x.Id == products.Id);
        if (existProduct == null) throw new Exception("Product Not Found");
        existProduct.PrdName = products.PrdName;
        existProduct.Stock = products.Stock;
        existProduct.Price = products.Price;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteProduct(int id)
    {
        var existingProduct = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);

        if (existingProduct == null) throw new Exception("Product Not Found");
        _context.Products.Remove(existingProduct);
        await _context.SaveChangesAsync();
    }

    public async Task<Product?> SearchById(int id)
    {
        return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
    }
}