using MediatR;
using ProductService.Application.Query;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;
using ProductService.Utility;

namespace ProductService.Application.Handler;

public class VerifyProductHandler:IRequestHandler<VerifyProductQuery,bool>
{
    private readonly IProductRepository _productRepository;

    public VerifyProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> Handle(VerifyProductQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _productRepository.VerifyProductAsync(request.Dto.ProductId,
                request.Dto.SellerId, cancellationToken);
            if (product == null)
                return false;
            return true;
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