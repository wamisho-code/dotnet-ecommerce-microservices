using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationService.Application.Repository;
using NotificationService.Infrastructure.Email;
using NotificationService.Messaging;

namespace NotificationService.DependencyInjection
{
    
}
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service,
        IConfiguration configuration)
    {
        // service.AddDbContext<AppDb>(options=>
        //     options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        service.AddScoped<IEmailSenderRepository,EmailSenderRepository>();
        return service;
    }

    public static IServiceCollection AddApplication(this IServiceCollection service,
        IConfiguration configuration)
    {
        service.AddLogging();
        service.AddMediatR(cfg=>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        service.AddMassTransit(x =>
        {
            x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("notification", false));
            x.AddConsumer<OrderCreatedConsumer>();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"], "/", h =>
                {
                    h.Username(configuration["RabbitMq:Username"]!);
                    h.Password(configuration["RabbitMq:Password"]!);
                });
                cfg.ConfigureEndpoints(context);
            });
        });
        return service;
    }

    // public static IServiceCollection AddPresentation(this IServiceCollection service)
    // {
    //     return service;
    // }
}