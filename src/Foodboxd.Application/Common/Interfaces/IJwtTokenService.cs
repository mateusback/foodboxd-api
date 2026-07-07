using Foodboxd.Application.Identity.Dtos;

namespace Foodboxd.Application.Common.Interfaces;

public interface IJwtTokenService
{
    AuthTokenDto GenerateToken(Guid userId, string email, string username);
}
