using MediatR;
using ProductService.Application.Command;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;

namespace ProductService.Application.Handler;

public class DeActivateProductHandler:IRequestHandler<DeActivateProductCommand>
{
    private readonly IProductRepository _productRepository;

    public DeActivateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Handle(DeActivateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetProductById(request.ProductId, cancellationToken);
        if (product == null)
            throw ProductException.ProductNotFound();
        if (product.SellerId != request.OwnerId)
            throw ProductException.ForbiddenOperation();

       await _productRepository.DeActivateAsync(product, cancellationToken);
        
    }
}