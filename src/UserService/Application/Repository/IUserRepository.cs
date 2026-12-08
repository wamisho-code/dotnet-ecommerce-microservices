using UserService.Domain;

namespace UserService.Application.Repository;

public interface IUserRepository
{
    Task AddUserAsync(User user,CancellationToken cancellationToken);
    Task<bool> CheckUserExistAsync(string email);

    Task<User?> UserExistsAsync(Guid id,CancellationToken cancellationToken);
    Task<bool> DeleteUserAsync(User user,CancellationToken cancellationToken);
}