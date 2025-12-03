namespace MyStudyMigration.Models;

/// <summary>
/// Representa a tabela de junção para o relacionamento N:N entre livros e categorias.
/// Mantemos uma entidade explícita para facilitar queries e evoluções futuras.
/// </summary>
public class BookCategory
{
    // Chave estrangeira para Book
    public int BookId { get; set; }

    // Navegação para Book (lado dependente)
    public required Book Book { get; set; }

    // Chave estrangeira para Category
    public int CategoryId { get; set; }

    // Navegação para Category (lado dependente)
    public required Category Category { get; set; }
}
