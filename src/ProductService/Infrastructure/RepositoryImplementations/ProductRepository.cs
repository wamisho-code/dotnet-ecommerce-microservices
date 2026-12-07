using Microsoft.EntityFrameworkCore;
using ProductService.Application.Dto;
using ProductService.Application.Repository;
using ProductService.Domain;
using ProductService.Domain.ProductException;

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
        try
        {
            _db.Products.AddAsync(product);
            await _db.SaveChangesAsync(cancellationToken);
            return product;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task<bool> DeleteProductAsync(Product product,CancellationToken cancellationToken)
    {
        try
        {
            _db.Products.Remove(product);
            _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task<List<ProductResponseDto>> GetAllProductAsync(Guid userId,CancellationToken cancellationToken)
    {
        try
        {
            var products =await _db.Products
                .OrderByDescending(p => p.CreatedAt)
                .Where(p=>p.SellerId!=userId)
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
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task<List<ProductResponseDto>> GetMyProductsAsync(Guid userId, CancellationToken cancellationToken)
    {
        try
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
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task<Product?> GetProductById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            return product;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }
    public async Task<Product?> VerifyProductAsync(Guid productId,Guid sellerId, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.Id == productId && p.SellerId==sellerId, cancellationToken);
            
            return product;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task UpdateProductDetails(Product product,UpdateProductDetailsDto dto, CancellationToken cancellationToken)
    {
        try
        {
            product.UpdateDetails(
                name:dto.Name,
                description:product.Description,
                imageUrl:product.ImageUrl,
                category:product.Category
                );
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (ProductException pe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task ReduceStockAsync(Product product,int quantity,
        CancellationToken cancellationToken)
    {
        try
        {
            product.ReduceStock(quantity);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (ProductException pe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }
    public async Task IncreaseStockAsync(Product product,int quantity,
        CancellationToken cancellationToken)
    {
        try
        {
            product.AddStock(quantity);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (ProductException pe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task ChangePriceAsync(Product product, decimal price, CancellationToken cancellationToken)
    {
        try
        {
            product.ChangePrice(price);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (ProductException pe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task ActivateAsync(Product product, CancellationToken cancellationToken)
    {
        try
        {
            product.Activate();
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (ProductException pe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }

    public async Task DeActivateAsync(Product product, CancellationToken cancellationToken)
    {
        try
        {
            product.Deactivate();
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (ProductException pe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }
}