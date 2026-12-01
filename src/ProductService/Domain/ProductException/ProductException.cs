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
    
    public static ProductException ProductNotFound(string message = "Product not found.")
    {
        return new ProductException(StatusCodes.Status404NotFound, message);
    }

    public static ProductException SomethingWentWrong(Exception e)
    {
        return new ProductException(StatusCodes.Status500InternalServerError, "Something went wrong",e);
    }
}