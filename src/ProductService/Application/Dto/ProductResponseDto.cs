namespace ProductService.Application.Dto;

public record ProductResponseDto
{
    public Guid Id { get; init; }
    public Guid SellerId { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
    public string Category { get; init; }
    
    public string ImageUrl { get; init; }
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
}