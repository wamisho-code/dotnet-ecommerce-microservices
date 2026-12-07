namespace ProductService.Domain.ProductException;

public class ProductException:Exception
{
    public int StatusCode { get; }
    public ProductException(int statusCode,string message) : base(message)
    {
        StatusCode = statusCode;
    }
    public ProductException(int statusCode, string message, Exception innerException) 
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
    public static ProductException ForbiddenOperation(string message = "Unauthorized.")
    {
        return new ProductException(StatusCodes.Status403Forbidden, message);
    }
    public static ProductException ProductNotFound(string message = "Product not found.")
    {
        return new ProductException(StatusCodes.Status404NotFound, message);
    }
    public static ProductException AccountNotFound(string message = "Account not found.")
    {
        return new ProductException(StatusCodes.Status404NotFound, message);
    }
    public static ProductException ProductOwnerNotFound(string message = "Product Owner not found.")
    {
        return new ProductException(StatusCodes.Status404NotFound, message);
    }
    public static ProductException NameRequired() =>
        new(StatusCodes.Status400BadRequest, "Product name is required");

    public static ProductException ImageUrlRequired() =>
        new(StatusCodes.Status400BadRequest, "ImageUrl  is required");

    public static ProductException NameTooLong() =>
        new(StatusCodes.Status400BadRequest, "Product name cannot exceed 100 characters");

    public static ProductException InvalidPrice() =>
        new(StatusCodes.Status400BadRequest, "Price must be greater than zero");

    public static ProductException NegativeStock() =>
        new(StatusCodes.Status400BadRequest, "Stock quantity cannot be negative");

    public static ProductException CategoryRequired() =>
        new(StatusCodes.Status400BadRequest, "Category is required");

    public static ProductException InvalidQuantity() =>
        new(StatusCodes.Status400BadRequest, "Quantity must be greater than zero");

    public static ProductException InsufficientStock(string name, int available, int requested) =>
        new(StatusCodes.Status409Conflict,
            $"Not enough stock for '{name}'. Available: {available}, requested: {requested}");

    public static ProductException SomethingWentWrong(Exception e)
    {
        return new ProductException(StatusCodes.Status500InternalServerError, "Something went wrong",e);
    }
    
}