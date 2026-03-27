using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Contracts.Dashboard;

namespace Portal.Application.Features.Dashboard.Queries.GetDashboard;

public sealed class GetDashboardQueryHandler : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDashboardQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var properties = await _context.Properties
            .AsNoTracking()
            .Where(p => p.InvestorId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        var totalValue = properties.Sum(p => p.CurrentValue);
        var totalPurchase = properties.Sum(p => p.PurchasePrice);
        var totalReturn = totalValue - totalPurchase;
        var returnPercentage = totalPurchase > 0 ? (totalReturn / totalPurchase) * 100 : 0;

        var monthlyPerformance = await GetMonthlyPerformanceAsync(userId, cancellationToken);

        var recentProperties = properties
            .Take(3)
            .Select(p => new PropertySummaryDto
            {
                Id = p.Id,
                Name = p.Name,
                City = p.City,
                Country = p.Country,
                CurrentValue = p.CurrentValue,
                ReturnPercentage = p.ReturnPercentage
            })
            .ToList();

        return new DashboardDto
        {
            TotalInvestmentValue = totalValue,
            TotalReturn = totalReturn,
            TotalReturnPercentage = returnPercentage,
            PropertyCount = properties.Count,
            MonthlyPerformance = monthlyPerformance,
            RecentProperties = recentProperties
        };
    }

    private async Task<IReadOnlyList<MonthlyPerformanceDto>> GetMonthlyPerformanceAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var rows = await (
                from pp in _context.PropertyPerformances.AsNoTracking()
                join p in _context.Properties.AsNoTracking() on pp.PropertyId equals p.Id
                where p.InvestorId == userId
                group pp by new { pp.Date.Year, pp.Date.Month } into g
                select new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Value = g.Sum(x => x.Value)
                })
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .Take(12)
            .ToListAsync(cancellationToken);

        return rows
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .Select(x => new MonthlyPerformanceDto
            {
                Month = new DateTime(x.Year, x.Month, 1, 0, 0, 0, DateTimeKind.Utc),
                Value = x.Value
            })
            .ToList();
    }
}
