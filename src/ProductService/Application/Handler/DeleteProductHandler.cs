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
        try
        {
            var product = await _productRepository.GetProductById(request.id, cancellationToken);
            if (product == null)
                throw ProductException.ProductNotFound($"Product with id:{request.id} is not found");
            return await _productRepository.DeleteProductAsync(product, cancellationToken);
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