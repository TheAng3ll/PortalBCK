using MediatR;
using Portal.Application.Contracts.Auth;

namespace Portal.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password, string? DeviceId) : IRequest<TokenResponseDto>;
