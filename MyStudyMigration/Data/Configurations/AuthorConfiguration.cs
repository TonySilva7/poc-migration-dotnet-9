using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStudyMigration.Models;

namespace MyStudyMigration.Data.Configurations;

/// <summary>
/// Configurações Fluent API para a entidade Author.
/// Mantemos a lógica aqui para deixar o DbContext mais enxuto e reaproveitável.
/// </summary>
public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("Authors");

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Email)
            .HasMaxLength(100);

        builder.HasIndex(a => a.Email);
    }
}
