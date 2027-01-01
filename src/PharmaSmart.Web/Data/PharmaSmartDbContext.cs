using Microsoft.EntityFrameworkCore;
using PharmaSmart.Web.Models;

namespace PharmaSmart.Web.Data;

public class PharmaSmartDbContext(DbContextOptions<PharmaSmartDbContext> options) : DbContext(options)
{
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<MedicineBatch> MedicineBatches => Set<MedicineBatch>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<ExpiryAction> ExpiryActions => Set<ExpiryAction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Medicine>().HasIndex(m => m.Code).IsUnique();
        modelBuilder.Entity<Medicine>().Property(m => m.UnitCost).HasPrecision(10, 2);
        modelBuilder.Entity<MedicineBatch>().Property(b => b.UnitCost).HasPrecision(10, 2);
        modelBuilder.Entity<ExpiryAction>().Property(a => a.ValueAtRisk).HasPrecision(12, 2);

        modelBuilder.Entity<MedicineBatch>()
            .HasOne(b => b.Medicine)
            .WithMany(m => m.Batches)
            .HasForeignKey(b => b.MedicineId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StockMovement>()
            .HasOne(m => m.MedicineBatch)
            .WithMany(b => b.StockMovements)
            .HasForeignKey(m => m.MedicineBatchId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExpiryAction>()
            .HasOne(a => a.MedicineBatch)
            .WithMany(b => b.ExpiryActions)
            .HasForeignKey(a => a.MedicineBatchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
