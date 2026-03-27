using Portal.Domain.Common;
using Portal.Domain.Enums;

namespace Portal.Domain.Entities;

public class Property : AuditableEntity
{
    private Property()
    {
    }

    public static Property Create(
        Guid id,
        Guid investorId,
        string name,
        string address,
        string city,
        string state,
        string country,
        PropertyType type,
        decimal purchasePrice,
        decimal currentValue,
        DateTime purchaseDate,
        PropertyStatus status)
    {
        return new Property
        {
            Id = id,
            InvestorId = investorId,
            Name = name,
            Address = address,
            City = city,
            State = state,
            Country = country,
            Type = type,
            PurchasePrice = purchasePrice,
            CurrentValue = currentValue,
            PurchaseDate = purchaseDate,
            Status = status,
            CreatedAt = DateTime.UtcNow
        };
    }

    public Guid Id { get; private set; }
    public Guid InvestorId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Address { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string State { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public PropertyType Type { get; private set; }
    public decimal PurchasePrice { get; private set; }
    public decimal CurrentValue { get; private set; }
    public DateTime PurchaseDate { get; private set; }
    public PropertyStatus Status { get; private set; }

    public Investor Investor { get; private set; } = null!;

    public ICollection<PropertyPerformance> PerformanceHistory { get; private set; } = new List<PropertyPerformance>();
    public ICollection<Document> Documents { get; private set; } = new List<Document>();

    public decimal ReturnPercentage =>
        PurchasePrice == 0 ? 0 : ((CurrentValue - PurchasePrice) / PurchasePrice) * 100;
}
