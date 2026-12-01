namespace AuthenticationService.Application.Repository;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}