using ProductService.Application.Dto;
using ProductService.Domain;

namespace ProductService.Application.Repository;

public interface IProductRepository
{
    Task<Product> AddProductAsync(Product product,CancellationToken cancellationToken);
    Task<bool> DeleteProductAsync(Product product,CancellationToken cancellationToken);
    Task<List<ProductResponseDto>> GetAllProductAsync(CancellationToken cancellationToken);
    Task<Product?> GetProductById(Guid id,CancellationToken cancellationToken);
  //  Task<Product?> CheckProductExist(Guid id, CancellationToken cancellationToken);
}