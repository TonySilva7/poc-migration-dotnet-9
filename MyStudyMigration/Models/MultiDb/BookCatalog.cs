namespace MyStudyMigration.Models.MultiDb;

/// <summary>
/// Representa um livro no banco de catálogo (PrimaryDb).
/// </summary>
public class BookCatalog
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public decimal Price { get; set; }
}
