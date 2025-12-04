using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Models.MultiDb;

namespace MyStudyMigration.Data.MultiDb;

/// <summary>
/// DbContext independente apontando para o banco de auditoria.
/// </summary>
public class AuditDbContext(DbContextOptions<AuditDbContext> options) : DbContext(options)
{
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(builder =>
        {
            builder.ToTable("AuditEntries", "audit");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Event).HasMaxLength(200).IsRequired();
            builder.Property(x => x.OccurredAt).HasColumnType("datetime2");
        });
    }
}
