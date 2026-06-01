using System.ComponentModel.DataAnnotations;

namespace ECommerce.DTOs;

public class ProductResponseDto
{
    public int Id { get; set; }
    public string PrdName { get; set; } = String.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

}