using Microsoft.EntityFrameworkCore;
using ProductService.Domain;

namespace ProductService.Infrastructure;

public class AppDb:DbContext
{
    public AppDb(DbContextOptions<AppDb> options):base(options){}
    public DbSet<Product> Products => Set<Product>();
}