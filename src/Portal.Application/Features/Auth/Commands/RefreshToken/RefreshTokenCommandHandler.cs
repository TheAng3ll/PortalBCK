using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Contracts.Auth;

namespace Portal.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, TokenResponseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public RefreshTokenCommandHandler(IApplicationDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<TokenResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var existing = await _context.RefreshTokens
            .FirstOrDefaultAsync(
                r => r.Token == request.RefreshToken && !r.IsRevoked && r.ExpiresAt > now,
                cancellationToken);

        if (existing is null)
        {
            throw new UnauthorizedAccessException("Refresh token inválido o expirado.");
        }

        var investor = await _context.Investors
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == existing.UserId, cancellationToken);

        if (investor is null)
        {
            throw new UnauthorizedAccessException("Usuario no encontrado.");
        }

        existing.Revoke();

        var accessToken = _jwtService.GenerateAccessToken(
            investor.Id,
            investor.Email,
            new[] { "Investor" });

        var newRefresh = _jwtService.CreateRefreshToken(investor.Id, request.DeviceId);
        _context.RefreshTokens.Add(newRefresh);
        await _context.SaveChangesAsync(cancellationToken);

        var expiresIn = _jwtService.GetAccessTokenExpirationSeconds();

        return new TokenResponseDto(accessToken, newRefresh.Token, expiresIn);
    }
}
