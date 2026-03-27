using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Contracts.Auth;

namespace Portal.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, TokenResponseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IJwtService jwtService,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<TokenResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var investor = await _context.Investors
            .FirstOrDefaultAsync(i => i.Email.ToLower() == email, cancellationToken);

        if (investor is null || string.IsNullOrEmpty(investor.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas.");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, investor.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas.");
        }

        var accessToken = _jwtService.GenerateAccessToken(
            investor.Id,
            investor.Email,
            new[] { "Investor" });

        var refresh = _jwtService.CreateRefreshToken(investor.Id, request.DeviceId);
        _context.RefreshTokens.Add(refresh);
        await _context.SaveChangesAsync(cancellationToken);

        var expiresIn = _jwtService.GetAccessTokenExpirationSeconds();

        return new TokenResponseDto(accessToken, refresh.Token, expiresIn);
    }
}
