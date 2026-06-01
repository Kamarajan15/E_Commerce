using ECommerce.DTOs;
using ECommerce.Entities;

namespace ECommerce.ServiceInterface;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetProducts();

    Task AddProducts(ProductCreateDto product);

    Task UpdateProduct(ProductUpdateDto product);

    Task DeleteProduct(int id);
    Task<ProductResponseDto?> SearchById(int Id);

}