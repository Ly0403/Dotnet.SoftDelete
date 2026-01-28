using Dotnet.SoftDelete.Domain.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace Dotnet.SoftDelete.Infrastructure.Database;

public sealed class Repository<T>(AppDbContext dbContext) : IRepository<T> where T : Entity
{
    public async Task AddAsync(T entity) =>
        await dbContext.AddAsync(entity);  

    public void Update(T entity) =>
        dbContext.Update(entity);

    public void Delete(T entity) =>
        dbContext.Remove(entity);
    
    //soft delete from implementation
    //public void Delete(T entity)
    //{
    //    EntityEntry<T> entityEntry = dbContext.Set<T>().Update(entity);
    //    entityEntry.Property(x => x.IsDeleted).CurrentValue = true;
    //    entityEntry.Property(x => x.DeletedAt).CurrentValue = DateTime.UtcNow;
    //}

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default,
        Func<T, bool>? predicate = null)
    {
        IQueryable<T> query = dbContext.Set<T>();
        return predicate is null ? 
            await query.ToListAsync(cancellationToken) 
            : query.Where(predicate);
    }
    public T? Get(Func<T, bool> predicate) =>
        dbContext.Set<T>().FirstOrDefault(predicate);
}