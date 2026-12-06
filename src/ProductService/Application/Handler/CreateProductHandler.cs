using MediatR;
using ProductService.Application.Command;
using ProductService.Application.Dto;
using ProductService.Application.Repository;
using ProductService.Domain;
using ProductService.Domain.ProductException;
using ProductService.Infrastructure.RepositoryImplementations;
using ProductService.Utility;

namespace ProductService.Application.Handler;

public class CreateProductHandler:IRequestHandler<CreatProductCommand,ProductResponseDto>
{
    private readonly IProductRepository _productRepository;

    public CreateProductHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponseDto> Handle(CreatProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var product = ProductObjectMappings.ToProduct(request.Dto,request.SellerId);
            var result= await _productRepository.AddProductAsync(product, cancellationToken);
            return ProductObjectMappings.ToProductResponseDto(result);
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