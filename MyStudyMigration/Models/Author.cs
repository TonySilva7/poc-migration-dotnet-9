namespace MyStudyMigration.Models;

/// <summary>
/// Representa um autor no sistema
/// Relacionamento: 1 Autor pode ter N Livros (1:N)
/// </summary>
public class Author
{
    // Propriedade: Chave primária
    // Por convenção, uma propriedade chamada "Id" ou "ClasseId" é automaticamente
    // reconhecida pelo EF como Primary Key
    public int Id { get; set; }

    // Propriedade: Nome do autor (obrigatório)
    // 'required' garante que não pode ser null (C# 11+)
    public required string Name { get; set; }

    // Propriedade: Email do autor (opcional)
    // O '?' indica que pode ser null
    public string? Email { get; set; }

    // Propriedade: Data de nascimento (opcional)
    public DateTime? BirthDate { get; set; }

    // Propriedade de navegação: Representa o relacionamento 1:N
    // Um autor pode ter vários livros
    // ICollection<Book> indica uma coleção de livros
    // Inicializamos com 'new List<Book>()' para evitar null reference
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
