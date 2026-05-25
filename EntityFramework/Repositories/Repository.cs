using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Repositories;

public class Repository<TEntity>(MyDbContext context) : IRepository<TEntity>
    where TEntity : class
{
    public DbSet<TEntity> Table { get; init; } = context.Set<TEntity>();

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}