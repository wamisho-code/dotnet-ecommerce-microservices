using MediatR;
using ProductService.Application.Dto;
using ProductService.Application.Query;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;

namespace ProductService.Application.Handler;

public class GetMyProductHandler:IRequestHandler<GetMyProductQuery,List<ProductResponseDto>>
{
    private readonly IProductRepository _productRepository;

    public GetMyProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductResponseDto>> Handle(GetMyProductQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _productRepository.GetMyProductsAsync(request.userId, cancellationToken);
            return result;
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