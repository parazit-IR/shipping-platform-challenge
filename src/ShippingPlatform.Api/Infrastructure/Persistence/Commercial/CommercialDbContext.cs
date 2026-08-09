using Microsoft.EntityFrameworkCore;
using ShippingPlatform.Api.Infrastructure.Persistence.Commercial.Entities;

namespace ShippingPlatform.Api.Infrastructure.Persistence.Commercial;

public sealed class CommercialDbContext(DbContextOptions<CommercialDbContext> options)
    : DbContext(options)
{
    public DbSet<CommercialCustomerRecord> CommercialCustomers => Set<CommercialCustomerRecord>();

    public DbSet<CommercialAgreementRecord> CommercialAgreements => Set<CommercialAgreementRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CommercialCustomerRecord>(entity =>
        {
            entity.ToTable("customers", "commercial");
            entity.HasKey(x => x.CustomerId);
            entity.Property(x => x.CustomerId).HasColumnName("customer_id").HasMaxLength(64);
            entity.Property(x => x.DisplayName).HasColumnName("display_name").IsRequired().HasMaxLength(256);
        });

        modelBuilder.Entity<CommercialAgreementRecord>(entity =>
        {
            entity.ToTable("agreements", "commercial");
            entity.HasKey(x => x.AgreementId);
            entity.Property(x => x.AgreementId).HasColumnName("agreement_id").HasMaxLength(64);
            entity.Property(x => x.CustomerId).HasColumnName("customer_id").IsRequired().HasMaxLength(64);
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        });
    }
}
