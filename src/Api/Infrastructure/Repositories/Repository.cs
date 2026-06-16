using FSTodo.Api.Common.Abstractions;
using FSTodo.Api.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace FSTodo.Api.Infrastructure.Repositories;

public class Repository<T>(FSTodoDbContext context) where T : Entity
{
    public async Task<List<T>> GetAsync(CancellationToken cancellationToken = default)
    {
        return await context.Set<T>().ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(
       Guid id,
       CancellationToken cancellationToken = default)
    {
        return await context.Set<T>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await context.Set<T>().AddAsync(entity, cancellationToken);
    }

    public void Delete(T entity)
    {
        context.Set<T>().Remove(entity);
    }
}
