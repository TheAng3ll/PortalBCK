namespace Portal.Application.Contracts.Auth;

public record LoginRequestDto(string Email, string Password, string? DeviceId);

public record RefreshRequestDto(string RefreshToken, string? DeviceId);

public record LogoutRequestDto(string? RefreshToken);

public record TokenResponseDto(string AccessToken, string RefreshToken, int ExpiresInSeconds, string TokenType = "Bearer");
