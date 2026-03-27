using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Title).HasMaxLength(200).IsRequired();
        builder.Property(d => d.FileName).HasMaxLength(500);
        builder.Property(d => d.FileUrl).HasMaxLength(1000);
        builder.Property(d => d.ContentType).HasMaxLength(100);

        builder.HasIndex(d => d.InvestorId);
        builder.HasIndex(d => d.PropertyId);
        builder.HasIndex(d => d.Type);
        builder.HasIndex(d => d.IsDeleted);

        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}
