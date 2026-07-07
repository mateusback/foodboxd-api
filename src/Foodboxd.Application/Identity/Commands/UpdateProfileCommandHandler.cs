using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Identity;
using Foodboxd.Application.Identity.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Identity.Commands;

public class UpdateProfileCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<UpdateProfileCommand, UserMeDto>
{
    public async Task<UserMeDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var profile = await db.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Profile not found.");

        profile.DisplayName = request.Request.DisplayName;
        profile.Bio = request.Request.Bio;
        profile.AvatarUrl = request.Request.AvatarUrl;
        profile.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return UserMeMapper.ToDto(profile, string.Empty);
    }
}
