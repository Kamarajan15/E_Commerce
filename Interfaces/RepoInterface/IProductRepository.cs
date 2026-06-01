using ECommerce.Entities;

namespace ECommerce.RepoInterface;

public interface IProductRepository
{
    Task<List<Product>> GetProducts();

    Task AddProducts(Product product);

    Task UpdateProduct(Product product);
    Task DeleteProduct(int id);

    Task<Product?> SearchById(int id);
}