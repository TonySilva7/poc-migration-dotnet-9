using MyStudyMigration.Models.MultiDb;
using MyStudyMigration.Services.Repositories;

namespace MyStudyMigration.Services.UnitOfWork;

/// <summary>
/// Interface do Unit of Work.
/// Define o contrato que centraliza:
/// - Acesso a repositórios (um por DbContext)
/// - Controle de transações (SaveChangesAsync)
///
/// O padrão UoW garante que:
/// 1. Todas as operações em múltiplos bancos sejam coordenadas
/// 2. Não haja "meio-termo" de salvamento (tudo ou nada)
/// 3. O código cliente não tenha que conhecer os detalhes de cada contexto
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    // ========== Repositórios para cada banco ==========
    /// <summary>
    /// Repositório do banco de catálogo (livros).
    /// </summary>
    IRepository<BookCatalog> BooksRepository { get; }

    /// <summary>
    /// Repositório do banco de auditoria (logs).
    /// </summary>
    IRepository<AuditLog> AuditRepository { get; }

    /// <summary>
    /// Repositório do banco de identidade (usuários).
    /// </summary>
    IRepository<UserProfile> UsersRepository { get; }

    // ========== Controle de transações ==========
    /// <summary>
    /// Inicia uma transação que abrange múltiplos contextos.
    /// Garante que ou todos salvam ou nenhum salva.
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Salva todas as mudanças pendentes em TODOS os contextos.
    /// Retorna quantos registros foram afetados.
    /// </summary>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Confirma a transação (commit).
    /// </summary>
    Task CommitAsync();

    /// <summary>
    /// Desfaz todas as mudanças não confirmadas (rollback).
    /// </summary>
    Task RollbackAsync();
}
