using Foodboxd.Application.Identity.Commands;
using Foodboxd.Application.Identity.Dtos;
using Foodboxd.Application.Identity.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Foodboxd.Api.Controllers;

[Route("api/v1/auth")]
public class AuthController : ApiControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public Task<AuthResponseDto> Register([FromBody] RegisterRequest request) =>
        Mediator.Send(new RegisterCommand(request));

    [HttpPost("login")]
    [AllowAnonymous]
    public Task<AuthResponseDto> Login([FromBody] LoginRequest request) =>
        Mediator.Send(new LoginCommand(request));

    [HttpGet("me")]
    [Authorize]
    public Task<UserMeDto> Me() => Mediator.Send(new GetMeQuery());
}
