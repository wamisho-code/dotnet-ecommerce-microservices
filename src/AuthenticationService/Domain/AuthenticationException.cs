namespace AuthenticationService.Domain;

public class AuthenticationException:Exception
{
    public int StatusCode { get; private set; }

    public AuthenticationException(int statusCode,string message):base(message)
    {
        StatusCode = statusCode;
    }
    
    public static AuthenticationException EmailIsRequired() =>
        new(StatusCodes.Status400BadRequest, "Email is required");

    public static AuthenticationException PasswordIsRequired() =>
        new(StatusCodes.Status400BadRequest, "Password is required");

    public static AuthenticationException EmailAlreadyExists() =>
        new(StatusCodes.Status409Conflict, "An account with this email already exists");

    public static AuthenticationException InvalidCredentials() =>
        new(StatusCodes.Status401Unauthorized, "Invalid email or password");
    
    public static AuthenticationException SomethingWentWrong(Exception e)
    {

        return new AuthenticationException(StatusCodes.Status500InternalServerError,
            $"Something went wrong !");
    }
}