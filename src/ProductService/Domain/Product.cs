namespace ProductService.Domain;
using ProductService.Domain.ProductException;


public class Product
{
    public Guid Id { get; private set; }
    public Guid SellerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Product() { } 
    public static Product Create(
        string name,
        string description,
        decimal price,
        int stockQuantity,
        string category,
        string imageUrl ,
        Guid sellerId)
    {
        ValidateName(name);
        ValidatePrice(price);
        ValidateImageUrl(imageUrl);
        if (stockQuantity < 0)
            throw ProductException.ProductException.NegativeStock();
        if (string.IsNullOrWhiteSpace(category))
            throw ProductException.ProductException.CategoryRequired();
        if(sellerId==Guid.Empty)
            throw ProductException.ProductException.ProductOwnerNotFound();
        return new Product
        {
            Id = Guid.NewGuid(),
            SellerId = sellerId,
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Price = price,
            StockQuantity = stockQuantity,
            Category = category.Trim(),
            ImageUrl = imageUrl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, string description, string category, string? imageUrl)
    {
        ValidateName(name);
        if (string.IsNullOrWhiteSpace(category))
            throw ProductException.ProductException.CategoryRequired();

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Category = category.Trim();
        ImageUrl ??= imageUrl;
        CompleteUpdate();
    }

    public void ChangePrice(decimal newPrice)
    {
        ValidatePrice(newPrice);
        Price = newPrice;
        CompleteUpdate();
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw ProductException.ProductException.InvalidQuantity();
        StockQuantity += quantity;
        CompleteUpdate();
    }

    public void ReduceStock(int quantity)   
    {
        if (quantity <= 0)
            throw ProductException.ProductException.InvalidQuantity();
        if (quantity > StockQuantity)
            throw ProductException.ProductException.InsufficientStock(Name, StockQuantity, quantity);
        StockQuantity -= quantity;
        CompleteUpdate();
    }

    public void Deactivate()
    {
        IsActive = false;
        CompleteUpdate();
    }

    public void Activate()
    {
        IsActive = true;
        CompleteUpdate();
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw ProductException.ProductException.NameRequired();
        if (name.Trim().Length > 100)
            throw ProductException.ProductException.NameTooLong();
    }

    private static void ValidateImageUrl(string image)
    {
        if (string.IsNullOrWhiteSpace(image))
            throw ProductException.ProductException.ImageUrlRequired();
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
            throw ProductException.ProductException.InvalidPrice();
    }

    private void CompleteUpdate() => UpdatedAt = DateTime.UtcNow;
}