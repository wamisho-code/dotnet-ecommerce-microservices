using MediatR;
using ProductService.Application.Command;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;

namespace ProductService.Application.Handler;

public class DeleteProductHandler:IRequestHandler<DeleteProductCommand,bool>
{
    private readonly IProductRepository _productRepository;

    public DeleteProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetProductById(request.productId, cancellationToken);
        if (product == null)
            throw ProductException.ProductNotFound();
        if (product.SellerId != request.ownerId)
            throw ProductException.ForbiddenOperation();
        return await _productRepository.DeleteProductAsync(product, cancellationToken);
        
    }
}