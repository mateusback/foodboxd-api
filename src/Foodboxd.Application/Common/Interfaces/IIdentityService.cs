using Foodboxd.Application.Identity.Dtos;

namespace Foodboxd.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<UserMeDto> GetUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
