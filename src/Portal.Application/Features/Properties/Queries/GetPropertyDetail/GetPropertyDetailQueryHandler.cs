using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Common;
using Portal.Application.Contracts.Properties;

namespace Portal.Application.Features.Properties.Queries.GetPropertyDetail;

public sealed class GetPropertyDetailQueryHandler : IRequestHandler<GetPropertyDetailQuery, PropertyDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetPropertyDetailQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PropertyDetailDto> Handle(GetPropertyDetailQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var property = await _context.Properties
            .AsNoTracking()
            .Include(p => p.PerformanceHistory)
            .Include(p => p.Documents)
            .FirstOrDefaultAsync(
                p => p.Id == request.PropertyId && p.InvestorId == userId,
                cancellationToken);

        if (property is null)
        {
            throw new NotFoundException("Propiedad no encontrada.");
        }

        var performanceHistory = property.PerformanceHistory
            .OrderByDescending(ph => ph.Date)
            .Take(12)
            .OrderBy(ph => ph.Date)
            .Select(ph => new PerformancePointDto
            {
                Id = ph.Id,
                Date = ph.Date,
                Value = ph.Value,
                RentalIncome = ph.RentalIncome,
                Expenses = ph.Expenses
            })
            .ToList();

        var documents = property.Documents
            .OrderByDescending(d => d.UploadedAt)
            .Select(d => new PropertyDocumentSummaryDto
            {
                Id = d.Id,
                Title = d.Title,
                Type = d.Type,
                UploadedAt = d.UploadedAt
            })
            .ToList();

        return new PropertyDetailDto
        {
            Id = property.Id,
            Name = property.Name,
            Address = property.Address,
            City = property.City,
            State = property.State,
            Country = property.Country,
            Type = property.Type,
            PurchasePrice = property.PurchasePrice,
            CurrentValue = property.CurrentValue,
            ReturnPercentage = property.ReturnPercentage,
            PurchaseDate = property.PurchaseDate,
            Status = property.Status,
            PerformanceHistory = performanceHistory,
            Documents = documents
        };
    }
}
