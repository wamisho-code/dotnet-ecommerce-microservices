using MassTransit;
using Microsoft.EntityFrameworkCore;
using OrderService.Application.Repository;
using OrderService.Infrastructure.DatabaseContext;
using OrderService.Infrastructure.RepositoryImplementation;

namespace OrderService.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service,
        IConfiguration configuration)
    {
        service.AddDbContext<AppDb>(options=>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        service.AddScoped<IOrderRepository,OrderRepository>();
        return service;
    }

    public static IServiceCollection AddApplication(this IServiceCollection service,
        IConfiguration configuration)
    {
        service.AddMediatR(cfg=>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        service.AddMassTransit(x =>
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"], "/", h =>
                {
                    h.Username(configuration["RabbitMq:Username"]!);
                    h.Password(configuration["RabbitMq:Password"]!);
                });
                cfg.ConfigureEndpoints(context);
            }));
    
        return service;
    }

    public static IServiceCollection AddPresentation(this IServiceCollection service)
    {
        service.AddControllers();
        return service;
    }
}