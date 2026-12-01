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

    public Task AddUserAsync(User user,CancellationToken cancellationToken)
    {
        try
        {
            _db.Users.AddAsync(user);
            _db.SaveChangesAsync(cancellationToken);
            return Task.CompletedTask;
        }
        catch (Exception e)
        {
            throw UserException.SomethingWentWrong(e);
        }
    }

    public async Task<User?> UserExistsAsync(Guid id,CancellationToken cancellationToken)
    {
        try
        {
            var user =await _db.Users
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
            return user;
        }
        catch (Exception e)
        {
            throw UserException.SomethingWentWrong(e);
        }
    }

    public async Task<bool> DeleteUserAsync(User user,CancellationToken cancellationToken)
    {
        try
        {
              _db.Users.Remove(user);
              await _db.SaveChangesAsync(cancellationToken);
              return true;
        }
        catch (Exception e)
        {
            throw UserException.SomethingWentWrong(e);
        }
    }
}