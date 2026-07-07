using Foodboxd.Application.Identity.Dtos;
using MediatR;

namespace Foodboxd.Application.Identity.Queries;

public record GetMeQuery : IRequest<UserMeDto>;
