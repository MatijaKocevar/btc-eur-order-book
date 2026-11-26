using Microsoft.EntityFrameworkCore;

namespace BsgOrderBook.Web.Data;

public sealed class AuditDbContext(DbContextOptions<AuditDbContext> options)
    : DbContext(options)
{
    public DbSet<OrderBookSnapshotEntity> OrderBookSnapshots => Set<OrderBookSnapshotEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<OrderBookSnapshotEntity>();
        entity.ToTable("OrderBookSnapshots");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.PayloadJson).IsRequired();
        entity.HasIndex(x => x.AcquiredAtUtc);
    }
}
