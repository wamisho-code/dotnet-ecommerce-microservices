using System.ComponentModel.DataAnnotations;

namespace ProductService.Application.Dto;

public record ChangePriceDto
{
    [Required(ErrorMessage = "Price is required")]
    [Range(typeof(decimal), "0.01", "10000000", ErrorMessage = "Price must be between 0.01 and 10,000,000")]
    public decimal Price { get; init; }
};