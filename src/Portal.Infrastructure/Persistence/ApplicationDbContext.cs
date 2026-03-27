using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Persistence;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Investor> Investors => Set<Investor>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyPerformance> PropertyPerformances => Set<PropertyPerformance>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
