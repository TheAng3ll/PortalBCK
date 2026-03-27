using Portal.Domain.Common;

namespace Portal.Domain.Entities;

public class PropertyPerformance : AuditableEntity
{
    private PropertyPerformance()
    {
    }

    public Guid Id { get; private set; }
    public Guid PropertyId { get; private set; }
    public DateTime Date { get; private set; }
    public decimal Value { get; private set; }
    public decimal? RentalIncome { get; private set; }
    public decimal? Expenses { get; private set; }

    public Property Property { get; private set; } = null!;
}
