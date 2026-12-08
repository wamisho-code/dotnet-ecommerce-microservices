using Microsoft.EntityFrameworkCore;

namespace UserService.Domain.DatabaseContext;

public class AppDb:DbContext
{
    public AppDb(DbContextOptions options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.FullName).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Phone).IsRequired();
            e.Property(u => u.AuthAccountId).IsRequired();
        });
    }
}