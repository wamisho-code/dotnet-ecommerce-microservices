using AuthenticationService.Domain;

namespace AuthenticationService.Application.Repository;

public interface IAuthRepository
{
    Task AddAsync(AuthAccount account, CancellationToken cancellationToken);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);
    Task<AuthAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}