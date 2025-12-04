namespace MyStudyMigration.Services.Repositories;

/// <summary>
/// Interface genérica para repositório.
/// Define operações CRUD básicas que qualquer repositório deve implementar.
/// </summary>
public interface IRepository<TEntity>
    where TEntity : class
{
    // ========== Consultas ==========
    /// <summary>
    /// Retorna todos os registros como IQueryable (permite composição de queries).
    /// </summary>
    IQueryable<TEntity> GetAll();

    /// <summary>
    /// Busca um registro por ID.
    /// </summary>
    Task<TEntity?> GetByIdAsync(object id);

    // ========== Operações de escrita ==========
    /// <summary>
    /// Adiciona uma entidade ao contexto (não persiste ainda).
    /// A persistência acontece quando SaveChanges é chamado no UoW.
    /// </summary>
    void Add(TEntity entity);

    /// <summary>
    /// Atualiza uma entidade (marca como modificada no contexto).
    /// </summary>
    void Update(TEntity entity);

    /// <summary>
    /// Remove uma entidade (marca como deletada no contexto).
    /// </summary>
    void Delete(TEntity entity);
}
