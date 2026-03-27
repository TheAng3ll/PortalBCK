using Portal.Domain.Enums;

namespace Portal.Application.Contracts.Profile;

public sealed class ProfileDto
{
    public Guid Id { get; init; }
    public string Email { get; init; } = "";
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    public string PhoneNumber { get; init; } = "";
    public InvestorType Type { get; init; }
    public KycStatus KycStatus { get; init; }
    public DateTime? DateOfBirth { get; init; }
}
