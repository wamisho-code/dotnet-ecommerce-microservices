using OrderService.Application.Repository;
using OrderService.Domain;
using OrderService.Domain.OrderException;
using OrderService.Infrastructure.DatabaseContext;

namespace OrderService.Infrastructure.RepositoryImplementation;

public class OrderRepository:IOrderRepository
{
    private readonly AppDb _db;

    public OrderRepository(AppDb db)
    {
        _db = db;
    }

    public Task AddOrderAsync(Order order, CancellationToken cancellationToken)
    {
        _db.Orders.AddAsync(order);
        _db.SaveChangesAsync(cancellationToken);
        return Task.CompletedTask;
        
    }
}