using MediatR;
using ProductService.Application.Command;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;
using ProductService.Utility;

namespace ProductService.Application.Handler;

public class UpdateProductDetailsHandler:IRequestHandler<UpdateProductDetailsCommand>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductDetailsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Handle(UpdateProductDetailsCommand request, 
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetProductById(request.ProductId, cancellationToken);
        if (product == null)
            throw ProductException.ProductNotFound();
        if (product.SellerId != request.OwnerId)
            throw ProductException.ForbiddenOperation();
        }
}