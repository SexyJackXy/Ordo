using Microsoft.EntityFrameworkCore;
using Models;

namespace Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Benutzer> Benutzer => Set<Benutzer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Requirement> Requirements => Set<Requirement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SeatingRequirement>()
            .HasKey(sr => new { sr.SeatId, sr.RequirementId });
    }
}