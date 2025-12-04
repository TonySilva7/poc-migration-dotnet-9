using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Models.MultiDb;

namespace MyStudyMigration.Data.MultiDb;

/// <summary>
/// DbContext conectando ao banco primário (por exemplo, catálogo de livros).
/// Todo o mapeamento está concentrado aqui, sem relação com outros bancos.
/// </summary>
public class PrimaryDbContext(DbContextOptions<PrimaryDbContext> options) : DbContext(options)
{
    public DbSet<BookCatalog> BookCatalog => Set<BookCatalog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookCatalog>(builder =>
        {
            builder.ToTable("Books", "catalog");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(300);
        });
    }
}
