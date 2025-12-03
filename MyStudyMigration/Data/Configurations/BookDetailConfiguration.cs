using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStudyMigration.Models;

namespace MyStudyMigration.Data.Configurations;

/// <summary>
/// Configura a entidade BookDetail, responsável pelo relacionamento 1:1 com Book.
/// </summary>
public class BookDetailConfiguration : IEntityTypeConfiguration<BookDetail>
{
    public void Configure(EntityTypeBuilder<BookDetail> builder)
    {
        builder.ToTable("BookDetails");

        builder.Property(bd => bd.Synopsis)
            .HasColumnType("TEXT");

        builder.Property(bd => bd.Publisher)
            .HasMaxLength(150);

        builder.Property(bd => bd.Language)
            .HasMaxLength(50);
    }
}
