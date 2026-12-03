using MediatR;

namespace OrderService.Application.Command;

public record CreateOrderCommand(CreateOrderDto Dto,Guid BuyerId):IRequest<Guid>;