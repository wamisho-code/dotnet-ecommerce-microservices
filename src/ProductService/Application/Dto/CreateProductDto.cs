using System.ComponentModel.DataAnnotations;

namespace ProductService.Application.Dto;

using System.ComponentModel.DataAnnotations;

public record CreateProductDto
{
    [Required(ErrorMessage = "Product name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Product name must be between 2 and 100 characters")]
    public string Name { get; init; } = string.Empty;
    [StringLength(50, ErrorMessage = "Description cannot exceed 1000 characters")]
    public Guid SellerId  { get; init; } 
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string Description { get; init; } = string.Empty;
    
    [Required(ErrorMessage = "Price is required")]
    [Range(typeof(decimal), "0.01", "10000000", ErrorMessage = "Price must be between 0.01 and 10,000,000")]
    public decimal Price { get; init; }
    
    [Required(ErrorMessage = "Stock Quantity is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
    public int StockQuantity { get; init; }
    
    [Required(ErrorMessage = "Category is required")]
    [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
    public string Category { get; init; } = string.Empty;

    [Required(ErrorMessage = "Product image is required")]
    [Url(ErrorMessage = "Image URL must be a valid URL")]
    public string ImageUrl { get; init; }
}