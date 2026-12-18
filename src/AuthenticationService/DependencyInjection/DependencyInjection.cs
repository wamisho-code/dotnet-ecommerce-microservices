using System.Text;
using AuthenticationService.Application.Dto;
using AuthenticationService.Application.Repository;
using AuthenticationService.Application.Validation;
using AuthenticationService.Infrastructure.DatabaseContext;
using AuthenticationService.Infrastructure.RepositoryImplementation;
using FluentValidation;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OrderService.Domain.OrderException;

namespace AuthenticationService.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service,
        IConfiguration configuration)
    {
        service.AddDbContext<AppDb>(options=>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        service.AddScoped<IAuthRepository,AuthRepository>();
        service.AddSingleton<IPasswordService, PasswordService>();
        service.AddScoped<ITokenService, TokenService>();
        
        // 3. JWT Authentication
        var jwtSecret = configuration["Jwt:SecretKey"]
                        ?? throw new InvalidOperationException("Jwt:SecretKey is missing from configuration.");

        service.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        return service;
    }

    public static IServiceCollection AddApplication(this IServiceCollection service,
        IConfiguration configuration)
    {
        service.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
        service.AddLogging();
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
        service.AddExceptionHandler<GlobalExceptionHandler>();
        service.AddProblemDetails();
        service.AddControllers();
        service.AddCors(options =>
        {
            options.AddPolicy("NextJsPolicy", policy =>
            {
                policy.WithOrigins("http://localhost:3000")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
        return service;
    }
}