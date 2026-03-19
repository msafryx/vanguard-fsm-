using Microsoft.EntityFrameworkCore;
using VanguardFSM.AuthService.Models;

namespace VanguardFSM.AuthService.Data;

public class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
    public DbSet<AuthUser> Users => Set<AuthUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuthUser>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // Seed compatible users for existing demo flows.
        modelBuilder.Entity<AuthUser>().HasData(
            new AuthUser { Id = 1, Username = "Close Worker (1km away)", Role = "Worker", PasswordHash = "password" },
            new AuthUser { Id = 2, Username = "Far Worker (20km away)", Role = "Worker", PasswordHash = "password" },
            new AuthUser { Id = 3, Username = "Admin", Role = "Admin", PasswordHash = "password" }
        );
    }
}
