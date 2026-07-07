using Foodboxd.Application.Identity.Dtos;
using Foodboxd.Domain.Entities;

namespace Foodboxd.Application.Identity;

public static class UserMeMapper
{
    public static UserMeDto ToDto(UserProfile profile, string email) =>
        new(
            profile.UserId,
            email,
            profile.Username,
            profile.DisplayName,
            profile.Bio,
            profile.AvatarUrl,
            profile.CanManageRestaurants);
}
