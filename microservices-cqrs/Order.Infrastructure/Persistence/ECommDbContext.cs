//ECommDbContext

using Microsoft.EntityFrameworkCore;
using ECom.Domain.Entities;

namespace ECom.Infrastructure.Persistence;

public class ECommDbContext : DbContext
{
    public ECommDbContext(DbContextOptions<ECommDbContext> options)
        : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.OwnsOne(x => x.CustomerName, n =>
            {
                n.Property(p => p.Value)
                    .HasColumnName("CustomerName")
                    .IsRequired();
            });

            builder.OwnsOne(x => x.TotalPrice, m =>
            {
                m.Property(p => p.Amount)
                    .HasColumnName("Amount")
                    .HasPrecision(18, 2);

                m.Property(p => p.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(5);
            });
        });
    }
}
