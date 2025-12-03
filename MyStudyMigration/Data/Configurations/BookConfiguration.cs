using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyStudyMigration.Models;

namespace MyStudyMigration.Data.Configurations;

/// <summary>
/// Configura a entidade Book e seus relacionamentos diretos.
/// </summary>
public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(b => b.ISBN)
            .HasMaxLength(13);

        builder.HasIndex(b => b.ISBN)
            .IsUnique();

        builder.Property(b => b.Price)
            .HasPrecision(18, 2);

        // Relacionamento N:1 - um Book pertence a um Author
        builder.HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relacionamento 1:1 - BookDetail depende de Book
        builder.HasOne(b => b.BookDetail)
            .WithOne(bd => bd.Book)
            .HasForeignKey<BookDetail>(bd => bd.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relacionamento N:N - usa a entidade de junção tipada BookCategory
        builder.HasMany(b => b.Categories)
            .WithMany(c => c.Books)
            .UsingEntity<BookCategory>();
    }
}
