using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Repositories;

public interface IRepository<TEntity> where TEntity : class
{
    public DbSet<TEntity> Table { get; init; }
    
    public Task SaveChangesAsync(CancellationToken cancellationToken = default);
}