using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Domain.Entities;
using Portal.Domain.Enums;

namespace Portal.Infrastructure.Persistence;

public static class AuthDbSeeder
{
    /// <summary>Solo desarrollo: crea un inversor de prueba si la tabla está vacía.</summary>
    public static async Task SeedDevelopmentUserAsync(
        ApplicationDbContext db,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        if (await db.Investors.AnyAsync(cancellationToken))
        {
            return;
        }

        var hash = passwordHasher.HashPassword("Password123!");
        var investor = Investor.Create(
            Guid.NewGuid(),
            "inversor@demo.local",
            "Demo",
            "Inversor",
            "+525555555555",
            InvestorType.Individual,
            KycStatus.Pending,
            dateOfBirth: null,
            passwordHash: hash);

        var propertyId = Guid.NewGuid();
        var property = Property.Create(
            propertyId,
            investor.Id,
            "Casa Demo Av. Revolución",
            "Av. Revolución 123",
            "Ciudad de México",
            "CDMX",
            "MX",
            PropertyType.Residential,
            2_500_000m,
            2_850_000m,
            DateTime.UtcNow.AddYears(-2),
            PropertyStatus.Active);

        db.Investors.Add(investor);
        db.Properties.Add(property);

        db.Documents.Add(Document.Create(
            Guid.NewGuid(),
            investor.Id,
            propertyId,
            "Contrato de compraventa",
            DocumentType.Contract,
            "contrato-compraventa.pdf",
            "https://example.com/docs/contrato-compraventa.pdf",
            "application/pdf",
            245_760,
            DateTime.UtcNow.AddDays(-60),
            isConfidential: true));

        db.Documents.Add(Document.Create(
            Guid.NewGuid(),
            investor.Id,
            propertyId,
            "Estado de cuenta Q4",
            DocumentType.Statement,
            "estado-cuenta-q4.pdf",
            "https://example.com/docs/estado-cuenta-q4.pdf",
            "application/pdf",
            128_000,
            DateTime.UtcNow.AddDays(-14),
            isConfidential: false));

        db.Documents.Add(Document.Create(
            Guid.NewGuid(),
            investor.Id,
            null,
            "Constancia fiscal anual",
            DocumentType.TaxForm,
            "constancia-fiscal.pdf",
            "https://example.com/docs/constancia-fiscal.pdf",
            "application/pdf",
            89_000,
            DateTime.UtcNow.AddDays(-120),
            isConfidential: true));

        await db.SaveChangesAsync(cancellationToken);
    }
}
