using EntityFramework.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework.Confgurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title).IsRequired();

        builder.Property(p => p.Description).IsRequired(false);

        builder.Property(p => p.Category).IsRequired(false);

        builder.Property(p => p.Price).IsRequired();
    }
}