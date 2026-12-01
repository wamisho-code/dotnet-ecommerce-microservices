using AuthenticationService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Infrastructure.DatabaseContext;

public class AppDb:DbContext
{
    public AppDb(DbContextOptions<AppDb>options):base(options){}
    public DbSet<AuthAccount> AuthAccounts => Set<AuthAccount>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuthAccount>(e =>
        {
            e.Property(a => a.Email).IsRequired();
            e.HasIndex(a => a.Email).IsUnique();
            e.Property(a => a.PasswordHash).IsRequired();
            e.Property(a => a.Role).HasConversion<string>()
                .HasMaxLength(20);
        });
    }
}