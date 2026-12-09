using FactoryDashboard.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FactoryDashboard.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Workstation> Workstations => Set<Workstation>();
        public DbSet<WorkstationTranslation> WorkstationTranslations => Set<WorkstationTranslation>();

        public DbSet<ProductionLog> ProductionLogs => Set<ProductionLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== رابطه یک‌به‌چند: Workstation ← WorkstationTranslation =====
            modelBuilder.Entity<Workstation>()
                .HasMany(w => w.Translations)
                .WithOne(t => t.Workstation)
                .HasForeignKey(t => t.WorkstationId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== ایندکس برای جستجوی سریع‌تر =====
            modelBuilder.Entity<WorkstationTranslation>()
                .HasIndex(t => new { t.WorkstationId, t.LanguageCode })
                .IsUnique();

            // Relation ProductionLog oneToMany with Workstation
            modelBuilder.Entity<ProductionLog>()
                .HasOne(p => p.Workstation)
                .WithMany()
                .HasForeignKey(p => p.WorkstationId)
                .OnDelete(DeleteBehavior.Restrict);

            // seed data
            modelBuilder.Entity<Workstation>().HasData(
                new Workstation { Id = 1, Code = "CUT-01", HourlyCapacity = 120, Status = WorkstationStatus.Active, CreatedAt = new DateTime(2026, 12, 1) },
                new Workstation { Id = 2, Code = "DRL-01", HourlyCapacity = 80, Status = WorkstationStatus.Active, CreatedAt = new DateTime(2026, 12, 1) },
                new Workstation { Id = 3, Code = "WLD-01", HourlyCapacity = 60, Status = WorkstationStatus.Maintenance, CreatedAt = new DateTime(2026, 12, 1) }
            );

            modelBuilder.Entity<WorkstationTranslation>().HasData(
                // Cutting
                new WorkstationTranslation { Id = 1, WorkstationId = 1, LanguageCode = "en", Name = "Cutting A" },
                new WorkstationTranslation { Id = 2, WorkstationId = 1, LanguageCode = "fa", Name = "برش A" },
                // Drilling
                new WorkstationTranslation { Id = 3, WorkstationId = 2, LanguageCode = "en", Name = "Drilling B" },
                new WorkstationTranslation { Id = 4, WorkstationId = 2, LanguageCode = "fa", Name = "سوراخ‌کاری B" },
                // Welding
                new WorkstationTranslation { Id = 5, WorkstationId = 3, LanguageCode = "en", Name = "Welding C" },
                new WorkstationTranslation { Id = 6, WorkstationId = 3, LanguageCode = "fa", Name = "جوشکاری C" }
            );

            // seed production logs (static)
            modelBuilder.Entity<ProductionLog>().HasData(
                new ProductionLog { Id = 1, WorkstationId = 1, LogDate = new DateTime(2026, 11, 1), Shift = 1, ProducedUnits = 120, DefectiveUnits = 3, Notes = "Normal shift", CreatedAt = new DateTime(2026, 11, 1) },
                new ProductionLog { Id = 2, WorkstationId = 1, LogDate = new DateTime(2026, 10, 1), Shift = 2, ProducedUnits = 115, DefectiveUnits = 5, Notes = "Minor issues", CreatedAt = new DateTime(2026, 10, 1) },
                new ProductionLog { Id = 3, WorkstationId = 2, LogDate = new DateTime(2026, 12, 1), Shift = 1, ProducedUnits = 80, DefectiveUnits = 2, Notes = null, CreatedAt = new DateTime(2026, 12, 1) },
                new ProductionLog { Id = 4, WorkstationId = 3, LogDate = new DateTime(2026, 11, 1), Shift = 3, ProducedUnits = 55, DefectiveUnits = 8, Notes = "Maintenance affected", CreatedAt = new DateTime(2026, 11, 1) }
            );
        }

        protected AppDbContext()
        {
        }
    }
}
