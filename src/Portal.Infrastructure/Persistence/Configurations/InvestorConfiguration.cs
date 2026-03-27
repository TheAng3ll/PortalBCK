using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class InvestorConfiguration : IEntityTypeConfiguration<Investor>
{
    public void Configure(EntityTypeBuilder<Investor> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Email).HasMaxLength(320).IsRequired();
        builder.Property(i => i.FirstName).HasMaxLength(200).IsRequired();
        builder.Property(i => i.LastName).HasMaxLength(200).IsRequired();
        builder.Property(i => i.PhoneNumber).HasMaxLength(50).IsRequired();
        builder.Property(i => i.PasswordHash).HasMaxLength(500);

        builder.HasMany(i => i.Properties)
            .WithOne(p => p.Investor)
            .HasForeignKey(p => p.InvestorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.Documents)
            .WithOne(d => d.Investor)
            .HasForeignKey(d => d.InvestorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.Email).IsUnique();
    }
}
