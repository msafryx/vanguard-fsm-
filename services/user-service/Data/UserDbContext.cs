using Microsoft.EntityFrameworkCore;
using VanguardFSM.Shared.Models;

namespace VanguardFSM.UserService.Data;

public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "Close Worker (1km away)",
                Role = "Worker",
                IsAvailable = true,
                LastKnownLocation = new NetTopologySuite.Geometries.Point(-0.1400, 51.5000) { SRID = 4326 }
            },
            new User
            {
                Id = 2,
                Name = "Far Worker (20km away)",
                Role = "Worker",
                IsAvailable = true,
                LastKnownLocation = new NetTopologySuite.Geometries.Point(-0.4543, 51.4700) { SRID = 4326 }
            },
            new User
            {
                Id = 3,
                Name = "Admin",
                Role = "Admin",
                IsAvailable = false
            }
        );
    }
}

