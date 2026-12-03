namespace OrderService.Application.Command;

public record VerifyProductRequestDto(Guid ProductId,Guid SellerId);