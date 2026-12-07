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
    
    public static DeleteProductCommand ToDeleteProductCommand(Guid productId,Guid ownerId)
        => new DeleteProductCommand{productId=productId,ownerId=ownerId};
    

    public static GetAllProductsQuery ToGetAllProductsQuery(Guid userId)
        => new GetAllProductsQuery(userId);

    public static GetProductByIdQuery ToGetProductByIdQuery(Guid id)
        => new GetProductByIdQuery { id = id };
    public static GetMyProductQuery ToGetMyProductQuery(Guid id)
        => new GetMyProductQuery( id);

    public static UpdateStockCommand ToUpdateStockCommand(OrderCreated orderCreated)
        => new UpdateStockCommand(orderCreated);

    public static UpdateProductDetailsCommand ToUpdateProductDetailsCommand(Guid productId,Guid ownerId, UpdateProductDetailsDto dto)
        => new UpdateProductDetailsCommand(productId,ownerId, dto);
    
    public static ChangePriceCommand ToChangePriceCommand(Guid productId,Guid ownerId, ChangePriceDto dto)
        => new ChangePriceCommand(productId, ownerId,dto);
    
    public static ActivateProductCommand ToActivateProductCommand(Guid productId,Guid ownerId)
        => new ActivateProductCommand(productId,ownerId);
    public static DeActivateProductCommand ToDeActivateProductCommand(Guid productId,Guid ownerId)
        => new DeActivateProductCommand(productId,ownerId);

    public static VerifyProductQuery ToVerifyProductQuery(VerifyProductRequestDto dto)
        => new VerifyProductQuery(dto);
}