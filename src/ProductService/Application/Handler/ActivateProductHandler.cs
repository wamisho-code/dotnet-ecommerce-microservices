using MediatR;
using ProductService.Application.Command;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;

namespace ProductService.Application.Handler;

public class ActivateProductHandler:IRequestHandler<ActivateProductCommand>
{
    private readonly IProductRepository _productRepository;

    public ActivateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Handle(ActivateProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _productRepository.GetProductById(request.id, cancellationToken);
            if (product == null)
                throw ProductException.ProductNotFound();
            await _productRepository.ActivateAsync(product, cancellationToken);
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