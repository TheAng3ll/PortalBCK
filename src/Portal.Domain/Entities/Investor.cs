using Portal.Domain.Common;
using Portal.Domain.Enums;

namespace Portal.Domain.Entities;

public class Investor : AuditableEntity
{
    private Investor()
    {
    }

    public static Investor Create(
        Guid id,
        string email,
        string firstName,
        string lastName,
        string phoneNumber,
        InvestorType type,
        KycStatus kycStatus,
        DateTime? dateOfBirth,
        string? passwordHash = null)
    {
        return new Investor
        {
            Id = id,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
            Type = type,
            KycStatus = kycStatus,
            DateOfBirth = dateOfBirth,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string firstName, string lastName, string phoneNumber, DateTime? dateOfBirth)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        PhoneNumber = phoneNumber.Trim();
        DateOfBirth = dateOfBirth;
        UpdatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public InvestorType Type { get; private set; }
    public KycStatus KycStatus { get; private set; }
    public DateTime? DateOfBirth { get; private set; }
    /// <summary>PBKDF2/BCrypt hash for local authentication; null when using external IdP/ERP only.</summary>
    public string? PasswordHash { get; private set; }

    public ICollection<Property> Properties { get; private set; } = new List<Property>();
    public ICollection<Document> Documents { get; private set; } = new List<Document>();
}
