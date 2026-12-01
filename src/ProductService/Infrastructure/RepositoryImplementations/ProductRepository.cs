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

    public async Task<List<ProductResponseDto>> GetAllProductAsync(CancellationToken cancellationToken)
    {
        try
        {
            var products =await _db.Products
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProductResponseDto
                {
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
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
}