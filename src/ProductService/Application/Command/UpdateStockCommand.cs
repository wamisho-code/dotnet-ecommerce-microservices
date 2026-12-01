using Contracts.Events;
using MediatR;

namespace ProductService.Application.Command;

public record UpdateStockCommand(OrderCreated OrderCreated):IRequest;