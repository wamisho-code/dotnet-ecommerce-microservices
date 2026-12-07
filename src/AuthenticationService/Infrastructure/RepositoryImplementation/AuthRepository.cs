using AuthenticationService.Application.Repository;
using AuthenticationService.Domain;
using AuthenticationService.Infrastructure.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Infrastructure.RepositoryImplementation;

public class AuthRepository:IAuthRepository
{
    private readonly AppDb _db;

    public AuthRepository(AppDb db)
    {
        _db = db;
    }

    public Task AddAsync(AuthAccount account, CancellationToken cancellationToken)
    {
        _db.AuthAccounts.AddAsync(account);
        _db.SaveChangesAsync(cancellationToken);
        return Task.CompletedTask;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken)
    {
        return _db.AuthAccounts.AnyAsync(a => a.Email == email, cancellationToken);
    }

    public Task<AuthAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _db.AuthAccounts
                .FirstOrDefaultAsync(a => a.Email == email, cancellationToken);
    }
}