using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;

namespace Portal.Application.Abstractions.Persistence;

public interface IApplicationDbContext
{
    DbSet<Investor> Investors { get; }
    DbSet<Property> Properties { get; }
    DbSet<PropertyPerformance> PropertyPerformances { get; }
    DbSet<Document> Documents { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
