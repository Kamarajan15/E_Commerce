using System.ComponentModel.DataAnnotations;

namespace ECommerce.DTOs;

public class ProductCreateDto
{
    [Required]
    public string PrdName { get; set; } = String.Empty;
    [Range(1, 100000)]
    public decimal Price { get; set; }
    [Range(1, 1000)]
    public int Stock { get; set; }

}