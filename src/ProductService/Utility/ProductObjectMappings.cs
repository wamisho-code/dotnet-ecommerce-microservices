using ProductService.Application.Command;
using ProductService.Application.Dto;
using ProductService.Application.Query;
using ProductService.Domain;

namespace ProductService.Utility;

public class ProductObjectMappings
{
    public static Product ToProduct(CreateProductDto dto)
    {
        return new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
        };
    }

    public static ProductResponseDto ToProductResponseDto(Product product)
    {
        return new ProductResponseDto
        {
            Id=product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CreatedAt = product.CreatedAt
        };
    }

    public static CreatProductCommand ToCreatProductCommand(CreateProductDto dto)
        =>new CreatProductCommand{Dto = dto};
    
    public static DeleteProductCommand ToDeleteProductCommand(Guid id)
        => new DeleteProductCommand{id = id};
    

    public static GetAllProductsQuery ToGetAllProductsQuery()
        => new GetAllProductsQuery();

    public static GetProductByIdQuery ToGetProductByIdQuery(Guid id)
        => new GetProductByIdQuery { id = id };
}