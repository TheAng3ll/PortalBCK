using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;

namespace Portal.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public LogoutCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId;
        if (!userId.HasValue)
        {
            throw new UnauthorizedAccessException("No autenticado.");
        }

        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(
                    r => r.Token == request.RefreshToken && r.UserId == userId.Value,
                    cancellationToken);
            if (token is not null && !token.IsRevoked)
            {
                token.Revoke();
            }
        }
        else
        {
            var tokens = await _context.RefreshTokens
                .Where(r => r.UserId == userId.Value && !r.IsRevoked)
                .ToListAsync(cancellationToken);
            foreach (var t in tokens)
            {
                t.Revoke();
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
