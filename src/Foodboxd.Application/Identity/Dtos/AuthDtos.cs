namespace Foodboxd.Application.Identity.Dtos;

public record RegisterRequest(string Email, string Password, string Username, string DisplayName);

public record LoginRequest(string Email, string Password);

public record AuthTokenDto(string AccessToken, DateTimeOffset ExpiresAt);

public record AuthResponseDto(AuthTokenDto Token, UserMeDto User);

public record UserMeDto(
    Guid Id,
    string Email,
    string Username,
    string DisplayName,
    string? Bio,
    string? AvatarUrl,
    bool CanManageRestaurants);

public record UpdateProfileRequest(string DisplayName, string? Bio, string? AvatarUrl);
