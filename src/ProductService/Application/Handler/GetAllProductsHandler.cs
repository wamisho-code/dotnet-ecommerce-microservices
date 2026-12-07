using MediatR;
using ProductService.Application.Dto;
using ProductService.Application.Query;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;

namespace ProductService.Application.Handler;

public class GetAllProductsHandler:IRequestHandler<GetAllProductsQuery,List<ProductResponseDto>>
{
    private readonly IProductRepository _productRepository;

    public GetAllProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductResponseDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            return await _productRepository.GetAllProductAsync(request.UserId,cancellationToken);
        }
        catch (ProductException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw ProductException.SomethingWentWrong(e);
        }
    }
}