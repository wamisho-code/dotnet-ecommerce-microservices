using OrderService.Domain;

namespace OrderService.Application.Repository;

public interface IOrderRepository
{
    Task AddOrderAsync(Order order, CancellationToken cancellationToken);
}