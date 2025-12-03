using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Models;

namespace MyStudyMigration.Data;

/// <summary>
/// DbContext é a classe principal do Entity Framework Core
/// Representa uma sessão com o banco de dados
/// Permite consultar e salvar dados
/// </summary>
public class AppDbContext : DbContext
{
    // Construtor: Recebe as opções de configuração do DbContext
    // Essas opções incluem a connection string e o provider (SQL Server)
    // O 'base(options)' passa as opções para a classe pai DbContext
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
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

    // DbSet<BookCategory>: Tabela de junção tipada para o relacionamento N:N
    public DbSet<BookCategory> BookCategories { get; set; }

    // ========== OnModelCreating: Configuração Fluent API ==========
    // Este método é chamado quando o modelo está sendo criado
    // Aqui configuramos relacionamentos, índices, constraints, etc.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Carrega automaticamente todas as configurações Fluent API definidas no assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
