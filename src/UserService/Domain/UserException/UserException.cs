namespace UserService.Domain;

public class UserException:Exception
{
    public int StatusCode { get; }
    public UserException(int statusCode,string message) : base(message)
    {
        StatusCode = statusCode;
    }

    public static UserException NameNotFound() =>
        new UserException(StatusCodes.Status400BadRequest, "Name is required");
    public static UserException EmailNotFound() =>
        new UserException(StatusCodes.Status400BadRequest, "Email is required");
    public static UserException EmailAlreadyTaken() =>
        new UserException(StatusCodes.Status400BadRequest, "Email already taken required");
    public static UserException PhoneNotFound() =>
        new UserException(StatusCodes.Status400BadRequest, "Phone is required");
    public static UserException AuthIdNotFound() =>
        new UserException(StatusCodes.Status400BadRequest, "User is not registered");
    public static UserException UserNotFound(Guid id) =>
        new UserException(StatusCodes.Status404NotFound, $"User with id: {id} not found.");
    public static UserException CreatedAtNotFound() =>
        new UserException(StatusCodes.Status404NotFound, $"User with time of registration not provided.");

    public static UserException SomethingWentWrong(Exception e) =>
        new UserException(StatusCodes.Status500InternalServerError, e.Message);
}