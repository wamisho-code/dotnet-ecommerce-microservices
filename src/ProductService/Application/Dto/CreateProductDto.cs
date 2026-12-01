using System.ComponentModel.DataAnnotations;

namespace ProductService.Application.Dto;

public record CreateProductDto
{
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(300,MinimumLength = 2,ErrorMessage = "Product name is required")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Product description is required")]
    [StringLength(1000,MinimumLength = 2,ErrorMessage = "Product description is required")]
    public string Description { get; set; }
    [Required(ErrorMessage = "Product price is required")]
    [Range(float.MaxValue,0.01)]
    public float Price { get; set; }
    
}