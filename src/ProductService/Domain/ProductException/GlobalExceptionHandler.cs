using Microsoft.AspNetCore.Diagnostics;

namespace ProductService.Domain.ProductException;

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

        if (exception is ProductException pe)
        {
            status = pe.StatusCode;
            message = pe.StatusCode >= 500 ? "Something went wrong!" : pe.Message;
            if (pe.StatusCode >= 500)
                _logger.LogError(pe, "ProductException: {Message}", pe.Message);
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