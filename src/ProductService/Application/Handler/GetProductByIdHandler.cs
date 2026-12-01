using MediatR;
using ProductService.Application.Dto;
using ProductService.Application.Query;
using ProductService.Application.Repository;
using ProductService.Domain.ProductException;
using ProductService.Utility;

namespace ProductService.Application.Handler;

public class GetProductByIdHandler:IRequestHandler<GetProductByIdQuery,ProductResponseDto>
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponseDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _productRepository.GetProductById(request.id, cancellationToken);
            if (product == null)
                throw ProductException.ProductNotFound($"Product with id:{request.id} is not found");
            return ProductObjectMappings.ToProductResponseDto(product);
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