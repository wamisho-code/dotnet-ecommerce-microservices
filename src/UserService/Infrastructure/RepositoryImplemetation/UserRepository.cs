using Microsoft.EntityFrameworkCore;
using UserService.Application.Repository;
using UserService.Domain;
using UserService.Domain.DatabaseContext;

namespace UserService.Infrastructure.RepositoryImplemetation;

public class UserRepository:IUserRepository
{
    private readonly AppDb _db;

    public UserRepository(AppDb db)
    {
        _db = db;
    }

    public async Task AddUserAsync(User user,CancellationToken cancellationToken)
    {
        _db.Users.AddAsync(user);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> CheckUserExistAsync(string email)
    {
        return await _db.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<User?> UserExistsAsync(Guid id,CancellationToken cancellationToken)
    {
        var user =await _db.Users
            .FirstOrDefaultAsync(u => u.AuthAccountId == id, cancellationToken);
        return user;
    }

    public async Task<bool> DeleteUserAsync(User user,CancellationToken cancellationToken)
    {
      _db.Users.Remove(user);
      await _db.SaveChangesAsync(cancellationToken);
      return true;
    }
}