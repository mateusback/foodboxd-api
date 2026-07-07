using Foodboxd.Application.Identity.Dtos;
using MediatR;

namespace Foodboxd.Application.Identity.Commands;

public record RegisterCommand(RegisterRequest Request) : IRequest<AuthResponseDto>;
