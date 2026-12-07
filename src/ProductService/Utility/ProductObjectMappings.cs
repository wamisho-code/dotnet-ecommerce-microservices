using Contracts.Events;
using ProductService.Application.Command;
using ProductService.Application.Dto;
using ProductService.Application.Query;
using ProductService.Domain;

namespace ProductService.Utility;

public class ProductObjectMappings
{
    public static Product ToProduct(CreateProductDto dto,Guid sellerId)
    {
        return Product.Create(
            name: dto.Name,
            description: dto.Name,
            imageUrl: dto.ImageUrl,
            price: dto.Price,
            stockQuantity: dto.StockQuantity,
            category: dto.Category,
            sellerId:sellerId
        );
    }
    

    public static ProductResponseDto ToProductResponseDto(Product product)
    {
        return new ProductResponseDto
        {
            Id=product.Id,
            SellerId = product.SellerId,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            StockQuantity = product.StockQuantity,
            Category = product.Category,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt
        };
    }

    public static CreatProductCommand ToCreatProductCommand(CreateProductDto dto,Guid sellerId)
        =>new CreatProductCommand{Dto = dto,SellerId = sellerId};
    
    public static DeleteProductCommand ToDeleteProductCommand(Guid id)
        => new DeleteProductCommand{id = id};
    

    public static GetAllProductsQuery ToGetAllProductsQuery(Guid userId)
        => new GetAllProductsQuery(userId);

    public static GetProductByIdQuery ToGetProductByIdQuery(Guid id)
        => new GetProductByIdQuery { id = id };
    public static GetMyProductQuery ToGetMyProductQuery(Guid id)
        => new GetMyProductQuery( id);

    public static UpdateStockCommand ToUpdateStockCommand(OrderCreated orderCreated)
        => new UpdateStockCommand(orderCreated);

    public static UpdateProductDetailsCommand ToUpdateProductDetailsCommand(Guid id, UpdateProductDetailsDto dto)
        => new UpdateProductDetailsCommand(id, dto);
    
    public static ChangePriceCommand ToChangePriceCommand(Guid id, ChangePriceDto dto)
        => new ChangePriceCommand(id, dto);
    
    public static ActivateProductCommand ToActivateProductCommand(Guid id)
        => new ActivateProductCommand(id);
    public static DeActivateProductCommand ToDeActivateProductCommand(Guid id)
        => new DeActivateProductCommand(id);

    public static VerifyProductQuery ToVerifyProductQuery(VerifyProductRequestDto dto)
        => new VerifyProductQuery(dto);
}