using ECommerce.Entities;
using ECommerce.DTOs;
using AutoMapper;

namespace ECommerce.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<ProductCreateDto, Product>();
        CreateMap<Product, ProductResponseDto>();
        CreateMap<ProductUpdateDto, Product>();
    }
}