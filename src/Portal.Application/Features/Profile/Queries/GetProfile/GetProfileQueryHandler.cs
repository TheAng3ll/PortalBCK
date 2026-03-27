using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Common;
using Portal.Application.Contracts.Profile;

namespace Portal.Application.Features.Profile.Queries.GetProfile;

public sealed class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, ProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetProfileQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ProfileDto> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var investor = await _context.Investors
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == userId, cancellationToken);

        if (investor is null)
        {
            throw new NotFoundException("Inversor no encontrado.");
        }

        return new ProfileDto
        {
            Id = investor.Id,
            Email = investor.Email,
            FirstName = investor.FirstName,
            LastName = investor.LastName,
            PhoneNumber = investor.PhoneNumber,
            Type = investor.Type,
            KycStatus = investor.KycStatus,
            DateOfBirth = investor.DateOfBirth
        };
    }
}
