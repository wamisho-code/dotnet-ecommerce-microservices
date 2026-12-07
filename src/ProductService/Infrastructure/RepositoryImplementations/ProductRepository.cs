using Microsoft.EntityFrameworkCore;
using ProductService.Application.Dto;
using ProductService.Application.Repository;
using ProductService.Domain;

namespace ProductService.Infrastructure.RepositoryImplementations;

public class ProductRepository:IProductRepository
{
    private readonly AppDb _db;

    public ProductRepository(AppDb db)
    {
        _db = db;
    }

    public async Task<Product> AddProductAsync(Product product,CancellationToken cancellationToken)
    {
        _db.Products.AddAsync(product);
        await _db.SaveChangesAsync(cancellationToken);
        return product;
    }

    public async Task<bool> DeleteProductAsync(Product product,CancellationToken cancellationToken)
    {
        _db.Products.Remove(product);
        _db.SaveChangesAsync(cancellationToken);
        return true;
    
    }

    public async Task<List<ProductResponseDto>> GetAllProductAsync(Guid userId,CancellationToken cancellationToken)
    {
        var products =await _db.Products
            .OrderByDescending(p => p.CreatedAt)
            .Where(p=>p.SellerId!=userId && p.IsActive)
            .Select(p => new ProductResponseDto
            {
                Id=p.Id,
                Name = p.Name,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Category = p.Category,
                StockQuantity = p.StockQuantity,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            }).ToListAsync(cancellationToken);
        return products;
    
    }

    public async Task<bool> CheckOwnershipAsync(Guid ownerId, Guid productId)
    {
        var isOwner = await _db.Products
            .AnyAsync(p => p.Id == productId && p.SellerId == ownerId);
        return isOwner;
    
    }

    public async Task<List<ProductResponseDto>> GetMyProductsAsync(Guid userId, CancellationToken cancellationToken)
    {
        
        var products =await _db.Products
            .OrderByDescending(p => p.CreatedAt)
            .Where(p=>p.SellerId==userId)
            .Select(p => new ProductResponseDto
            {
                Id=p.Id,
                Name = p.Name,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                Price = p.Price,
                Category = p.Category,
                StockQuantity = p.StockQuantity,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            }).ToListAsync(cancellationToken);
        return products;
    
    }

    public async Task<Product?> GetProductById(Guid id, CancellationToken cancellationToken)
    {
        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        return product;
    }
    public async Task<Product?> VerifyProductAsync(Guid productId,Guid sellerId, CancellationToken cancellationToken)
    {
        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.Id == productId && p.SellerId==sellerId, cancellationToken);
        return product;
    }

    public async Task UpdateProductDetails(Product product,UpdateProductDetailsDto dto, CancellationToken cancellationToken)
    {
        product.UpdateDetails(
            name:dto.Name,
            description:product.Description,
            imageUrl:product.ImageUrl,
            category:product.Category
            );
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ReduceStockAsync(Product product,int quantity,
        CancellationToken cancellationToken)
    {
        product.ReduceStock(quantity);
        await _db.SaveChangesAsync(cancellationToken);
    }
    public async Task IncreaseStockAsync(Product product,int quantity,
        CancellationToken cancellationToken)
    {
        product.AddStock(quantity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangePriceAsync(Product product, decimal price, CancellationToken cancellationToken)
    {
        product.ChangePrice(price);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateAsync(Product product, CancellationToken cancellationToken)
    {
        product.Activate();
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeActivateAsync(Product product, CancellationToken cancellationToken)
    {
        product.Deactivate();
        await _db.SaveChangesAsync(cancellationToken);
    }
}