using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStudyMigration.Models;

namespace MyStudyMigration.Data.Configurations;

/// <summary>
/// Centraliza as regras da tabela de junção BookCategory.
/// </summary>
public class BookCategoryConfiguration : IEntityTypeConfiguration<BookCategory>
{
    public void Configure(EntityTypeBuilder<BookCategory> builder)
    {
        builder.ToTable("BookCategories");

        builder.HasKey(j => new { j.BookId, j.CategoryId });

        builder
            .HasOne(j => j.Book)
            .WithMany()
            .HasForeignKey(j => j.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(j => j.Category)
            .WithMany()
            .HasForeignKey(j => j.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
