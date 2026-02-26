using Microsoft.EntityFrameworkCore;
using OilRigManagementV8.Models;

namespace OilRigManagementV8.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<OilRig> OilRigs { get; set; }
        public DbSet<Well> Wells { get; set; }
        public DbSet<MaintenanceLog> MaintenanceLogs { get; set; }
        public DbSet<ProductionRecord> ProductionRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Well>()
                .HasOne(w => w.OilRig)
                .WithMany(r => r.Wells)
                .HasForeignKey(w => w.OilRigId)
                .OnDelete(DeleteBehavior.Restrict);  // Changed from default cascade

            modelBuilder.Entity<MaintenanceLog>()
                .HasOne(m => m.OilRig)
                .WithMany(r => r.MaintenanceLogs)
                .HasForeignKey(m => m.OilRigId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductionRecord>()
                .HasOne(p => p.OilRig)
                .WithMany(r => r.ProductionRecords)
                .HasForeignKey(p => p.OilRigId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductionRecord>()
                .HasOne(p => p.Well)
                .WithMany(w => w.ProductionRecords)
                .HasForeignKey(p => p.WellId)
                .OnDelete(DeleteBehavior.Restrict);  // Changed from default cascade

            // Fix decimal precision warnings
            modelBuilder.Entity<MaintenanceLog>()
                .Property(m => m.Cost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OilRig>()
                .Property(o => o.DailyOperatingCost)
                .HasPrecision(18, 2);
        }
    }
}
