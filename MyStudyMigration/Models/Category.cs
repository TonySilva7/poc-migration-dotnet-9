namespace MyStudyMigration.Models;

/// <summary>
/// Representa uma categoria/gênero de livros
/// Relacionamento: N:N com Book (várias categorias para vários livros)
/// </summary>
public class Category
{
    // Chave primária
    public int Id { get; set; }

    // Nome da categoria (ex: "Ficção Científica", "Romance", "Terror")
    public required string Name { get; set; }

    // Descrição da categoria (opcional)
    public string? Description { get; set; }

    // ========== Relacionamento N:N com Book ==========
    // Coleção de livros que pertencem a esta categoria
    // A tabela intermediária está mapeada na entidade BookCategory
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
