namespace MyStudyMigration.Models;

/// <summary>
/// Representa detalhes adicionais de um livro
/// Relacionamento: 1:1 com Book
/// Esta é a entidade DEPENDENTE (possui a chave estrangeira)
/// </summary>
public class BookDetail
{
    // Chave primária que também é chave estrangeira
    // Em relacionamentos 1:1, é comum a PK do dependente ser também a FK
    // Isso garante que só existe 1 BookDetail para cada Book
    public int Id { get; set; }

    // Sinopse/Resumo do livro
    public string? Synopsis { get; set; }

    // Número de páginas
    public int? NumberOfPages { get; set; }

    // Editora
    public string? Publisher { get; set; }

    // Idioma do livro
    public string? Language { get; set; }

    // ========== Relacionamento 1:1 com Book ==========
    // Chave estrangeira: Referencia o Book
    // Note que BookId é igual a Id (relacionamento 1:1 com PK compartilhada)
    public int BookId { get; set; }

    // Propriedade de navegação: Permite navegar de BookDetail para Book
    public Book? Book { get; set; }
}
