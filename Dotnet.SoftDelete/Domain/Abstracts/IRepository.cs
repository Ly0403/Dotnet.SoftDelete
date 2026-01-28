using System.Linq.Expressions;

namespace Dotnet.SoftDelete.Domain.Abstracts;

public interface IRepository<T> where T : Entity
{
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default,
        Func<T, bool>? predicate = null);
    T? Get(Func<T, bool> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}