using EntityFramework.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework.Confgurations;

public class ImportHashConfiguration : IEntityTypeConfiguration<ImportHash>
{
    public void Configure(EntityTypeBuilder<ImportHash> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(x => x.Name);

        builder.Property(x => x.Hash)
            .IsRequired();
    }
}