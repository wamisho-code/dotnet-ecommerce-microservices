using Microsoft.AspNetCore.Diagnostics;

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

        if (exception is OrderException oe)
        {
            status = oe.StatusCode;
            message = oe.StatusCode >= 500 ? "Something went wrong!" : oe.Message;
            if (oe.StatusCode >= 500)
                _logger.LogError(oe, "ProductException: {Message}", oe.Message);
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