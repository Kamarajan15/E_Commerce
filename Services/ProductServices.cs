using AutoMapper;
using ECommerce.DTOs;
using ECommerce.Entities;
using ECommerce.RepoInterface;
using ECommerce.ServiceInterface;

namespace ECommerce.Service;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    public ProductService(IProductRepository repository, IMapper mapper)
    {
        _productRepository = repository;
        _mapper = mapper;
    }
    public async Task<List<ProductResponseDto>> GetProducts()
    {
        var product = await _productRepository.GetProducts();
        return _mapper.Map<List<ProductResponseDto>>(product);
    }
    public async Task AddProducts(ProductCreateDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        await _productRepository.AddProducts(product);
    }

    public async Task UpdateProduct(ProductUpdateDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        await _productRepository.UpdateProduct(product);
    }

    public async Task DeleteProduct(int id)
    {
        await _productRepository.DeleteProduct(id);
    }
    public async Task<ProductResponseDto?> SearchById(int id)
    {
        var product = await _productRepository.SearchById(id);
        if (product == null) return null;
        return _mapper.Map<ProductResponseDto>(product);
    }
}