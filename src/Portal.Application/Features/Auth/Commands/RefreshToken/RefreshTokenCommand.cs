using MediatR;
using Portal.Application.Contracts.Auth;

namespace Portal.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken, string? DeviceId) : IRequest<TokenResponseDto>;
