using Microsoft.EntityFrameworkCore;

namespace MyStudyMigration.Services.Repositories;

/// <summary>
/// Implementação genérica de repositório.
/// Funciona com qualquer DbContext e entidade.
/// </summary>
public class Repository<TEntity>(DbContext context) : IRepository<TEntity>
    where TEntity : class
{
    private readonly DbContext _context = context;

    public IQueryable<TEntity> GetAll()
    {
        // Retorna IQueryable sem rastreamento (otimiza leitura)
        return _context.Set<TEntity>().AsNoTracking();
    }

    public async Task<TEntity?> GetByIdAsync(object id)
    {
        // Busca por PK no banco
        return await _context.Set<TEntity>().FindAsync(id);
    }

    public void Add(TEntity entity)
    {
        // Marca como "adicionado" no contexto
        _context.Set<TEntity>().Add(entity);
    }

    public void Update(TEntity entity)
    {
        // Marca como "modificado" no contexto
        _context.Set<TEntity>().Update(entity);
    }

    public void Delete(TEntity entity)
    {
        // Marca como "deletado" no contexto
        _context.Set<TEntity>().Remove(entity);
    }
}
