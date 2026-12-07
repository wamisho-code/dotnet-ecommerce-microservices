namespace OrderService.Domain.OrderException;

public class OrderException:Exception
{
    public int StatusCode { get; }
    public OrderException (int statusCode,string message):base(message)
    {
        StatusCode = statusCode;
    }
    public static OrderException SellerBuyerOverlap()
    {
        return new OrderException(StatusCodes.Status400BadRequest, "You can't order Your own product to your self");
    }
    public static OrderException NoProductIdFound()
    {
        return new OrderException(StatusCodes.Status404NotFound, "Product can't be found");
    }
    public static OrderException NoSellerIdFound()
    {
        return new OrderException(StatusCodes.Status404NotFound, "Seller can't be found");
    }
    public static OrderException NoBuyerIdFound()
    {
        return new OrderException(StatusCodes.Status404NotFound, "Buyer can't be found");
    }

    public static OrderException QuantityLessThanZero()
    {
        return new OrderException(StatusCodes.Status400BadRequest, "Quantity can't be less thank zero");
    }

    public static OrderException NoEmailFound()
    {
        return new OrderException(StatusCodes.Status400BadRequest, "Email is required");
    }

    public static OrderException SomethingWentWrong(Exception e)
    {
        return new OrderException(StatusCodes.Status500InternalServerError, e.Message);
    }
    
}