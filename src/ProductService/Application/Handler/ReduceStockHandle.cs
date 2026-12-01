using MediatR;
using ProductService.Application.Command;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;

namespace ProductService.Application.Handler;

public class ReduceStockHandle:IRequestHandler<UpdateStockCommand>
{
    private readonly IProductRepository _productRepository;

    public ReduceStockHandle(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task Handle(UpdateStockCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var message = request.OrderCreated;
            var product = await _productRepository.GetProductById(message.ProductId,cancellationToken);
            if(product==null)
                throw ProductException.ProductNotFound();
            await _productRepository.ReduceStockAsync(product, message.Quantity, cancellationToken);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}