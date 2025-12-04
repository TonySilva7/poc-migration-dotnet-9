using Microsoft.EntityFrameworkCore.Storage;
using MyStudyMigration.Data.MultiDb;
using MyStudyMigration.Models.MultiDb;
using MyStudyMigration.Services.Repositories;

namespace MyStudyMigration.Services.UnitOfWork;

/// <summary>
/// Implementação do Unit of Work.
/// Gerencia múltiplos DbContexts como se fossem uma unidade coordenada.
///
/// Responsabilidades:
/// 1. Criar repositórios lazy (sob demanda) para cada contexto
/// 2. Manter referência a transações ativas
/// 3. Coordenar SaveChanges entre os 3 bancos
/// 4. Garantir commit/rollback consistentes
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly PrimaryDbContext _primaryDb;
    private readonly AuditDbContext _auditDb;
    private readonly IdentityDbContext _identityDb;

    // Transação distribuída (se suportada pelo banco)
    // Em um scenario real com múltiplos servidores, seria mais complexo
    private IDbContextTransaction? _transaction;

    // ========== Repositórios lazy-loaded ==========
    private IRepository<BookCatalog>? _booksRepository;
    private IRepository<AuditLog>? _auditRepository;
    private IRepository<UserProfile>? _usersRepository;

    public UnitOfWork(
        PrimaryDbContext primaryDb,
        AuditDbContext auditDb,
        IdentityDbContext identityDb
    )
    {
        _primaryDb = primaryDb;
        _auditDb = auditDb;
        _identityDb = identityDb;
    }

    // ========== Repositórios (criados sob demanda) ==========
    public IRepository<BookCatalog> BooksRepository =>
        _booksRepository ??= new Repository<BookCatalog>(_primaryDb);

    public IRepository<AuditLog> AuditRepository =>
        _auditRepository ??= new Repository<AuditLog>(_auditDb);

    public IRepository<UserProfile> UsersRepository =>
        _usersRepository ??= new Repository<UserProfile>(_identityDb);

    // ========== Controle de Transações ==========
    /// <summary>
    /// Inicia transação no contexto primário.
    /// Nota: Em um cenário real com múltiplos servidores SQL,
    /// seria necessário usar TransactionScope ou Distributed Transactions (mais complexo).
    /// Para um SQL Server único, começamos a transação no contexto principal.
    /// </summary>
    public async Task BeginTransactionAsync()
    {
        // Inicia transação no PrimaryDb (o contexto "principal")
        _transaction = await _primaryDb.Database.BeginTransactionAsync();
    }

    /// <summary>
    /// Salva mudanças em TODOS os contextos.
    /// Importante: cada contexto tem seu próprio SaveChanges,
    /// pois trabalham com bancos diferentes.
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        // Se não há transação ativa, inicia uma implicitamente
        if (_transaction == null)
        {
            await BeginTransactionAsync();
        }

        try
        {
            // Salva mudanças em cada contexto
            var primaryChanges = await _primaryDb.SaveChangesAsync();
            var auditChanges = await _auditDb.SaveChangesAsync();
            var identityChanges = await _identityDb.SaveChangesAsync();

            // Retorna o total de registros afetados
            return primaryChanges + auditChanges + identityChanges;
        }
        catch
        {
            // Se algo der errado, faz rollback
            await RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Confirma a transação (commit).
    /// Todas as mudanças ficam permanentes no banco.
    /// </summary>
    public async Task CommitAsync()
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
            }
            _transaction = null;
        }
    }

    /// <summary>
    /// Desfaz todas as mudanças não confirmadas (rollback).
    /// </summary>
    public async Task RollbackAsync()
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
            }
            _transaction = null;
        }
    }

    /// <summary>
    /// Libera recursos (transações, contextos).
    /// Implementa IAsyncDisposable para uso com "using" async.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }

        await _primaryDb.DisposeAsync();
        await _auditDb.DisposeAsync();
        await _identityDb.DisposeAsync();

        GC.SuppressFinalize(this);
    }
}
