using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Models.MultiDb;

namespace MyStudyMigration.Data.MultiDb;

/// <summary>
/// DbContext separado para o banco de identidade/usuários.
/// </summary>
public class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>(builder =>
        {
            builder.ToTable("Users", "identity");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(150);
            builder.Property(x => x.DisplayName).HasMaxLength(150);
        });
    }
}
