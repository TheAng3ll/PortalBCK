using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Configurations;

public class PropertyPerformanceConfiguration : IEntityTypeConfiguration<PropertyPerformance>
{
    public void Configure(EntityTypeBuilder<PropertyPerformance> builder)
    {
        builder.HasKey(pp => pp.Id);

        builder.Property(pp => pp.Value).HasPrecision(18, 2);
        builder.Property(pp => pp.RentalIncome).HasPrecision(18, 2);
        builder.Property(pp => pp.Expenses).HasPrecision(18, 2);

        builder.HasIndex(pp => pp.PropertyId);
        builder.HasIndex(pp => pp.Date);
    }
}
