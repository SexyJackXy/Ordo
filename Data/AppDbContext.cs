using Microsoft.EntityFrameworkCore;
using Models;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Benutzer> Benutzer => Set<Benutzer>();
}