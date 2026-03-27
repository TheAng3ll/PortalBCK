using Portal.Domain.Entities;

namespace Portal.Application.Abstractions.Identity;

public interface IJwtService
{
    string GenerateAccessToken(Guid userId, string email, IReadOnlyList<string> roles);
    RefreshToken CreateRefreshToken(Guid userId, string? deviceId);
    int GetAccessTokenExpirationSeconds();
}
