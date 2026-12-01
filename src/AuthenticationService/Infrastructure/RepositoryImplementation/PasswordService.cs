using AuthenticationService.Application.Repository;

namespace AuthenticationService.Infrastructure.RepositoryImplementation;
using Microsoft.AspNetCore.Identity;


public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string passwordHash, string password) =>
        _hasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
}