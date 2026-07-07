using Foodboxd.Application.Identity.Dtos;
using MediatR;

namespace Foodboxd.Application.Identity.Commands;

public record UpdateProfileCommand(UpdateProfileRequest Request) : IRequest<UserMeDto>;
