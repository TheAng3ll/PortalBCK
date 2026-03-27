using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Contracts.Properties;

namespace Portal.Application.Features.Properties.Queries.GetProperties;

public sealed class GetPropertiesQueryHandler : IRequestHandler<GetPropertiesQuery, IReadOnlyList<PropertyDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetPropertiesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<PropertyDto>> Handle(GetPropertiesQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        return await _context.Properties
            .AsNoTracking()
            .Where(p => p.InvestorId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PropertyDto
            {
                Id = p.Id,
                Name = p.Name,
                Address = p.Address,
                City = p.City,
                State = p.State,
                Country = p.Country,
                Type = p.Type,
                PurchasePrice = p.PurchasePrice,
                CurrentValue = p.CurrentValue,
                ReturnPercentage = p.PurchasePrice == 0
                    ? 0
                    : ((p.CurrentValue - p.PurchasePrice) / p.PurchasePrice) * 100,
                PurchaseDate = p.PurchaseDate,
                Status = p.Status
            })
            .ToListAsync(cancellationToken);
    }
}
