using Dotnet.SoftDelete.Domain.Abstracts;

namespace Dotnet.SoftDelete.Infrastructure.Database;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken);
}
