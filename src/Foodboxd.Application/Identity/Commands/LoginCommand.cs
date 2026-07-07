using Foodboxd.Application.Identity.Dtos;
using MediatR;

namespace Foodboxd.Application.Identity.Commands;

public record LoginCommand(LoginRequest Request) : IRequest<AuthResponseDto>;
