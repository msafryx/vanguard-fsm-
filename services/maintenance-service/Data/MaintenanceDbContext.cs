using Microsoft.EntityFrameworkCore;
using VanguardFSM.Shared.Models;
using VanguardFSM.Shared.Enums;

namespace VanguardFSM.MaintenanceService.Data;

public class MaintenanceDbContext(DbContextOptions<MaintenanceDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>().HasData(
            new TaskItem
            {
                Id = 1,
                Title = "Repair AC - Customer A",
                Description = "Standard maintenance.",
                Status = ServiceStatus.Incoming,
                Location = new NetTopologySuite.Geometries.Point(-0.1278, 51.5074) { SRID = 4326 }
            }
        );
    }
}

