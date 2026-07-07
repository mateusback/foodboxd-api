using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Identity.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Identity.Queries;

public class GetMeQueryHandler(IIdentityService identityService, ICurrentUserService currentUser)
    : IRequestHandler<GetMeQuery, UserMeDto>
{
    public async Task<UserMeDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        return await identityService.GetUserAsync(currentUser.UserId.Value, cancellationToken);
    }
}
