using Portal.Domain.Enums;

namespace Portal.Application.Contracts.Properties;

public sealed class PropertyDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Address { get; init; } = null!;
    public string City { get; init; } = null!;
    public string State { get; init; } = null!;
    public string Country { get; init; } = null!;
    public PropertyType Type { get; init; }
    public decimal PurchasePrice { get; init; }
    public decimal CurrentValue { get; init; }
    public decimal ReturnPercentage { get; init; }
    public DateTime PurchaseDate { get; init; }
    public PropertyStatus Status { get; init; }
}

public sealed class PropertyDetailDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Address { get; init; } = null!;
    public string City { get; init; } = null!;
    public string State { get; init; } = null!;
    public string Country { get; init; } = null!;
    public PropertyType Type { get; init; }
    public decimal PurchasePrice { get; init; }
    public decimal CurrentValue { get; init; }
    public decimal ReturnPercentage { get; init; }
    public DateTime PurchaseDate { get; init; }
    public PropertyStatus Status { get; init; }
    public IReadOnlyList<PerformancePointDto> PerformanceHistory { get; init; } = Array.Empty<PerformancePointDto>();
    public IReadOnlyList<PropertyDocumentSummaryDto> Documents { get; init; } = Array.Empty<PropertyDocumentSummaryDto>();
}

public sealed class PerformancePointDto
{
    public Guid Id { get; init; }
    public DateTime Date { get; init; }
    public decimal Value { get; init; }
    public decimal? RentalIncome { get; init; }
    public decimal? Expenses { get; init; }
}

public sealed class PropertyDocumentSummaryDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public DocumentType Type { get; init; }
    public DateTime? UploadedAt { get; init; }
}
