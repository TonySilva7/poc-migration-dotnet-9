namespace MyStudyMigration.Models;

/// <summary>
/// Representa um livro no sistema
/// Relacionamentos:
/// - N:1 com Author (vários livros para 1 autor)
/// - 1:1 com BookDetail (1 livro tem 1 detalhe)
/// - N:N com Category (vários livros podem ter várias categorias)
/// </summary>
public class Book
{
    // Chave primária
    public int Id { get; set; }

    // Título do livro (obrigatório)
    public required string Title { get; set; }

    // ISBN - Código internacional do livro (opcional)
    public string? ISBN { get; set; }

    // Ano de publicação
    public int PublicationYear { get; set; }

    // Preço do livro
    public decimal Price { get; set; }

    // ========== Relacionamento N:1 com Author ==========
    // Chave estrangeira: Referencia o Id do Author
    // Por convenção, propriedades no formato "NomeClasseId" são reconhecidas como FK
    public int AuthorId { get; set; }

    // Propriedade de navegação: Permite navegar do Book para o Author
    // O '?' indica que pode ser null durante a criação do objeto
    public Author? Author { get; set; }

    // ========== Relacionamento 1:1 com BookDetail ==========
    // Não precisa de FK aqui pois BookDetail é o dependente (tem a FK)
    // Propriedade de navegação para os detalhes do livro
    public BookDetail? BookDetail { get; set; }

    // ========== Relacionamento N:N com Category ==========
    // Coleção de categorias que este livro pertence
    // A tabela de junção explícita está representada por BookCategory
    public ICollection<Category> Categories { get; set; } = new List<Category>();
}
