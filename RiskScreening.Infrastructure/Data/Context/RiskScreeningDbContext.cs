using Microsoft.EntityFrameworkCore;
using RiskScreening.Infrastructure.Data.Entities;

namespace RiskScreening.Infrastructure.Data.Context;

public partial class RiskScreeningDbContext : DbContext
{
    public RiskScreeningDbContext()
    {
    }

    public RiskScreeningDbContext(DbContextOptions<RiskScreeningDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApiClient> ApiClients { get; set; }
    public virtual DbSet<Provider> Providers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApiClient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ApiClien__3214EC07C33DA08E");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_ApiClients_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ApiClients_IsActive");
        });

        modelBuilder.Entity<Provider>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Provider__3214EC078EA2DB4D");

            entity.HasIndex(e => e.TaxId, "IX_Providers_TaxId")
                .IsUnique()
                .HasFilter("([IsDeleted]=(0))");

            entity.Property(e => e.LastModifiedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Providers_LastModifiedAt");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}