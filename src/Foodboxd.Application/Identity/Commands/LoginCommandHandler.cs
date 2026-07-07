using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Identity.Dtos;
using MediatR;

namespace Foodboxd.Application.Identity.Commands;

public class LoginCommandHandler(IIdentityService identityService)
    : IRequestHandler<LoginCommand, AuthResponseDto>
{
    public Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken) =>
        identityService.LoginAsync(request.Request, cancellationToken);
}
