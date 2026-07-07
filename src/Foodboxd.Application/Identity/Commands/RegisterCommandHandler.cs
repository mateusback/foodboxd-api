using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Application.Identity.Dtos;
using MediatR;

namespace Foodboxd.Application.Identity.Commands;

public class RegisterCommandHandler(IIdentityService identityService)
    : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    public Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken) =>
        identityService.RegisterAsync(request.Request, cancellationToken);
}
