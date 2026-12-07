using System.Security.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using AuthenticationException = AuthenticationService.Domain.AuthenticationException;

namespace OrderService.Domain.OrderException;

public class GlobalExceptionHandler:IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext,
        Exception exception, CancellationToken cancellationToken)
    {
        int status;
        string message;

        if (exception is AuthenticationException ae)
        {
            status = ae.StatusCode;
            message = ae.StatusCode >= 500 ? "Something went wrong!" : ae.Message;
            if (ae.StatusCode >= 500)
                _logger.LogError(ae, "ProductException: {Message}", ae.Message);
        }
        else
        {
            status = StatusCodes.Status500InternalServerError;
            message = "Something went wrong!";
            _logger.LogError(exception, "Unhandled exception");
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsync(message, cancellationToken);
        return true; 
    }
}