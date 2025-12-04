using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Models.MultiDb;
using MyStudyMigration.Services.UnitOfWork;

namespace MyStudyMigration.Services;

/// <summary>
/// Serviço que demonstra como trabalhar com múltiplos DbContexts usando Unit of Work.
///
/// Benefícios do padrão UoW:
/// - Centraliza a lógica de múltiplos bancos em um único lugar
/// - Código cliente não precisa conhecer detalhes de cada contexto
/// - Facilita transações coordenadas (tudo ou nada)
/// - Mais fácil testar (pode ser mockado)
/// </summary>
public class MultiDbOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;

    public MultiDbOrchestrator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Consulta as três bases e retorna uma visão agregada.
    /// Usa repositórios do UoW (sem conhecer os contextos).
    /// </summary>
    public async Task<AggregatedInfo> FetchAggregatedInfoAsync(string userEmail)
    {
        // Busca usuário pelo email
        var user = await _unitOfWork.UsersRepository.GetByIdAsync(userEmail);

        // Busca últimos 5 livros (IQueryable permite composição)
        var latestBooks = await _unitOfWork
            .BooksRepository.GetAll()
            .OrderByDescending(b => b.Id)
            .Take(5)
            .ToListAsync();

        // Busca última entrada de auditoria
        var lastAudit = await _unitOfWork
            .AuditRepository.GetAll()
            .OrderByDescending(a => a.OccurredAt)
            .FirstOrDefaultAsync();

        return new AggregatedInfo(user, latestBooks, lastAudit);
    }

    /// <summary>
    /// Exemplo de operação transacional: grava em múltiplos bancos.
    /// O UoW garante que ou tudo é salvo ou nada é salvo.
    /// </summary>
    public async Task RecordBookPurchaseAsync(BookCatalog book, string userEmail)
    {
        // Inicia transação que abrange todos os 3 bancos
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Busca usuário
            var user = await _unitOfWork.UsersRepository.GetByIdAsync(userEmail);
            if (user == null)
            {
                throw new InvalidOperationException($"Usuário não encontrado: {userEmail}");
            }

            // Cria registro de auditoria
            var auditLog = new AuditLog
            {
                Event = $"Book purchased: {book.Title}",
                OccurredAt = DateTime.UtcNow,
                Payload = $"User={user.Id};BookId={book.Id}",
            };

            // Adiciona ao repositório de auditoria (sem salvar ainda)
            _unitOfWork.AuditRepository.Add(auditLog);

            // Salva mudanças em TODOS os repositórios (3 bancos)
            var affectedRows = await _unitOfWork.SaveChangesAsync();

            // Confirma a transação (commit)
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            // Se algo der errado, rollback automático
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}

public record AggregatedInfo(
    UserProfile? User,
    IReadOnlyCollection<BookCatalog> LatestBooks,
    AuditLog? LastAudit
);
