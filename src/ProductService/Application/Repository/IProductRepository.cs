using ProductService.Application.Dto;
using ProductService.Domain;

namespace ProductService.Application.Repository;

public interface IProductRepository
{
    Task<Product> AddProductAsync(Product product,CancellationToken cancellationToken);
    Task<bool> DeleteProductAsync(Product product,CancellationToken cancellationToken);
    Task<List<ProductResponseDto>> GetAllProductAsync(Guid userId,CancellationToken cancellationToken);
    Task<Product?> GetProductById(Guid id,CancellationToken cancellationToken);
    Task<List<ProductResponseDto>> GetMyProductsAsync(Guid userId,CancellationToken cancellationToken);

    
    Task<Product?> VerifyProductAsync(Guid productId, Guid sellerId, CancellationToken cancellationToken);

    Task UpdateProductDetails(Product product,UpdateProductDetailsDto dto,
        CancellationToken cancellationToken);
    Task ReduceStockAsync(Product product,int quantity,CancellationToken cancellationToken);
    Task IncreaseStockAsync(Product product,int quantity,CancellationToken cancellationToken);
    Task<bool> CheckOwnershipAsync(Guid ownerId, Guid productId);
    
    Task ChangePriceAsync(Product product,decimal price,CancellationToken cancellationToken);
    Task ActivateAsync(Product product,CancellationToken cancellationToken);
    Task DeActivateAsync(Product product,CancellationToken cancellationToken);

    
    //  Task<Product?> CheckProductExist(Guid id, CancellationToken cancellationToken);
}