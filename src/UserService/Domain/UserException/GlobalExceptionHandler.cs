using Microsoft.AspNetCore.Diagnostics;
using UserService.Domain;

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

        if (exception is UserException ue)
        {
            status = ue.StatusCode;
            message = ue.StatusCode >= 500 ? "Something went wrong!" : ue.Message;
            if (ue.StatusCode >= 500)
                _logger.LogError(ue, "ProductException: {Message}", ue.Message);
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