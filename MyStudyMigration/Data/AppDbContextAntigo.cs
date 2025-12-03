using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Models;

namespace MyStudyMigration.Data;

/// <summary>
/// DbContext é a classe principal do Entity Framework Core
/// Representa uma sessão com o banco de dados
/// Permite consultar e salvar dados
/// </summary>
public class AppDbContextExemplo : DbContext
{
    // Construtor: Recebe as opções de configuração do DbContext
    // Essas opções incluem a connection string e o provider (SQL Server)
    // O 'base(options)' passa as opções para a classe pai DbContext
    public AppDbContextExemplo(DbContextOptions<AppDbContextExemplo> options) : base(options)
    {
    }

    // ========== DbSets: Representam as tabelas no banco de dados ==========

    // DbSet<Author>: Representa a tabela de Autores
    // Permite fazer queries LINQ como: Authors.Where(a => a.Name.Contains("João"))
    public DbSet<Author> Authors { get; set; }

    // DbSet<Book>: Representa a tabela de Livros
    public DbSet<Book> Books { get; set; }

    // DbSet<BookDetail>: Representa a tabela de Detalhes dos Livros
    public DbSet<BookDetail> BookDetails { get; set; }

    // DbSet<Category>: Representa a tabela de Categorias
    public DbSet<Category> Categories { get; set; }

    // ========== OnModelCreating: Configuração Fluent API ==========
    // Este método é chamado quando o modelo está sendo criado
    // Aqui configuramos relacionamentos, índices, constraints, etc.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== Configuração da entidade Author =====
        modelBuilder.Entity<Author>(entity =>
        {
            // Define que a tabela se chamará "Authors"
            entity.ToTable("Authors");

            // Configura a coluna Name como obrigatória com tamanho máximo
            entity.Property(a => a.Name)
                .IsRequired()           // NOT NULL
                .HasMaxLength(200);     // VARCHAR(200)

            // Configura a coluna Email
            entity.Property(a => a.Email)
                .HasMaxLength(100);

            // Cria um índice no Email para buscas mais rápidas
            entity.HasIndex(a => a.Email);
        });

        // ===== Configuração da entidade Book =====
        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");

            // Configura Title
            entity.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(300);

            // Configura ISBN
            entity.Property(b => b.ISBN)
                .HasMaxLength(13);      // ISBN-13 tem 13 dígitos

            // Cria índice único no ISBN (não pode repetir)
            entity.HasIndex(b => b.ISBN)
                .IsUnique();

            // Configura o tipo decimal com precisão
            // DECIMAL(18,2) = 18 dígitos no total, 2 após a vírgula
            entity.Property(b => b.Price)
                .HasPrecision(18, 2);

            // ===== Configuração do relacionamento N:1 com Author =====
            // Um livro tem um autor (N:1)
            // Um autor tem vários livros (1:N)
            entity.HasOne(b => b.Author)           // Book tem 1 Author
                .WithMany(a => a.Books)            // Author tem muitos Books
                .HasForeignKey(b => b.AuthorId)    // FK é AuthorId
                .OnDelete(DeleteBehavior.Restrict); // Não permite deletar autor se tem livros

            // ===== Configuração do relacionamento 1:1 com BookDetail =====
            entity.HasOne(b => b.BookDetail)       // Book tem 1 BookDetail
                .WithOne(bd => bd.Book)            // BookDetail tem 1 Book
                .HasForeignKey<BookDetail>(bd => bd.BookId)  // FK está em BookDetail
                .OnDelete(DeleteBehavior.Cascade); // Deletar Book deleta BookDetail
        });

        // ===== Configuração da entidade BookDetail =====
        modelBuilder.Entity<BookDetail>(entity =>
        {
            entity.ToTable("BookDetails");

            // Configura Synopsis como TEXT (string sem limite)
            entity.Property(bd => bd.Synopsis)
                .HasColumnType("TEXT");

            entity.Property(bd => bd.Publisher)
                .HasMaxLength(150);

            entity.Property(bd => bd.Language)
                .HasMaxLength(50);
        });

        // ===== Configuração da entidade Category =====
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            // Cria índice único no Name (não pode ter categoria duplicada)
            entity.HasIndex(c => c.Name)
                .IsUnique();

            // ===== Configuração do relacionamento N:N com Book =====
            // No EF Core 5+, podemos configurar N:N de forma simples
            // O EF cria automaticamente a tabela de junção "BookCategory"
            entity.HasMany(c => c.Books)           // Category tem muitos Books
                .WithMany(b => b.Categories)       // Book tem muitas Categories
                .UsingEntity<Dictionary<string, object>>(
                    "BookCategory",                // Nome da tabela de junção
                    j => j.HasOne<Book>()         // Configuração do lado Book
                        .WithMany()
                        .HasForeignKey("BookId")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<Category>()     // Configuração do lado Category
                        .WithMany()
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Cascade)
                );
        });
    }
}
