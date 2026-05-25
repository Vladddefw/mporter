using EntityFramework.Confgurations;
using EntityFramework.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework;

public class MyDbContext(DbContextOptions<MyDbContext> options) : DbContext(options)
{
    DbSet<ImportHash> ImportHashes { get; set; }

    DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ImportHashConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
    }
}