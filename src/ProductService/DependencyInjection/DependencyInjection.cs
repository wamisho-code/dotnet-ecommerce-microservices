using Microsoft.EntityFrameworkCore;
using ProductService.Application.Repository;
using ProductService.Infrastructure;
using ProductService.Infrastructure.RepositoryImplementations;

namespace ProductService.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service,
        IConfiguration configuration)
    {
        service.AddDbContext<AppDb>(options=>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        service.AddScoped<IProductRepository, ProductRepository>();
        return service;
    }

    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddMediatR(cfg=>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
    
        return service;
    }

    public static IServiceCollection AddPresentation(this IServiceCollection service)
    {
        service.AddControllers();
        return service;
    }
}