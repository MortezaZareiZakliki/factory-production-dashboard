using FactoryDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace FactoryDashboard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Workstation> Workstations => Set<Workstation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // seed data
            modelBuilder.Entity<Workstation>().HasData(
                new Workstation { Id = 1, Name = "Cutting A", Code = "CUT-01", HourlyCapacity = 120, Status = WorkstationStatus.Active, CreatedAt = new DateTime(2026, 12, 1) },
                new Workstation { Id = 2, Name = "Drilling B", Code = "DRL-01", HourlyCapacity = 80, Status = WorkstationStatus.Active, CreatedAt = new DateTime(2026, 12, 1) },
                new Workstation { Id = 3, Name = "Welding C", Code = "WLD-01", HourlyCapacity = 60, Status = WorkstationStatus.Maintenance, CreatedAt = new DateTime(2026, 12, 1) }
            );
        }

        protected AppDbContext()
        {
        }
    }
}
