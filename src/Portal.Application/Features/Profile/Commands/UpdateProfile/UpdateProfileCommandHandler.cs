using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Common;
using Portal.Application.Contracts.Profile;

namespace Portal.Application.Features.Profile.Commands.UpdateProfile;

public sealed class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, ProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateProfileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<ProfileDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var first = request.FirstName?.Trim() ?? "";
        var last = request.LastName?.Trim() ?? "";
        if (first.Length == 0 || last.Length == 0)
        {
            throw new BadRequestException("Nombre y apellido son obligatorios.");
        }

        if (first.Length > 200 || last.Length > 200)
        {
            throw new BadRequestException("Nombre y apellido no pueden superar 200 caracteres.");
        }

        var phone = request.PhoneNumber?.Trim() ?? "";
        if (phone.Length > 50)
        {
            throw new BadRequestException("El teléfono no puede superar 50 caracteres.");
        }

        var investor = await _context.Investors
            .FirstOrDefaultAsync(i => i.Id == userId, cancellationToken);

        if (investor is null)
        {
            throw new NotFoundException("Inversor no encontrado.");
        }

        investor.UpdateProfile(first, last, phone, request.DateOfBirth);
        await _context.SaveChangesAsync(cancellationToken);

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
