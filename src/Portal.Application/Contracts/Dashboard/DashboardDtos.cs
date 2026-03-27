namespace Portal.Application.Contracts.Dashboard;

public sealed class DashboardDto
{
    public decimal TotalInvestmentValue { get; init; }
    public decimal TotalReturn { get; init; }
    public decimal TotalReturnPercentage { get; init; }
    public int PropertyCount { get; init; }
    public IReadOnlyList<MonthlyPerformanceDto> MonthlyPerformance { get; init; } = Array.Empty<MonthlyPerformanceDto>();
    public IReadOnlyList<PropertySummaryDto> RecentProperties { get; init; } = Array.Empty<PropertySummaryDto>();
}

public sealed class MonthlyPerformanceDto
{
    public DateTime Month { get; init; }
    public decimal Value { get; init; }
}

public sealed class PropertySummaryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string City { get; init; } = null!;
    public string Country { get; init; } = null!;
    public decimal CurrentValue { get; init; }
    public decimal ReturnPercentage { get; init; }
}
