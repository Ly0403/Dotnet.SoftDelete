namespace Dotnet.SoftDelete.Domain.Abstracts;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
