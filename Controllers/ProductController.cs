using Microsoft.AspNetCore.Mvc;
using ECommerce.Entities;
using ECommerce.ServiceInterface;
using ECommerce.DTOs;

namespace ECommerce.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _productService.GetProducts();
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> AddProducts(ProductCreateDto dto)
    {

        await _productService.AddProducts(dto);
        return Ok("Product added Succesfully");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(ProductUpdateDto products)
    {
        await _productService.UpdateProduct(products);
        return Ok("Product Updated Succesfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _productService.DeleteProduct(id);
        return Ok("Product Deleted Succesfully");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> SearchById(int id)
    {
        var product = await _productService.SearchById(id);
        if (product == null)
        {
            throw new Exception("Product Not Found");
        }
        return Ok(product);
    }
}