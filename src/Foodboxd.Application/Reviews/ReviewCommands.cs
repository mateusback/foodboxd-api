using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Reviews.Dtos;
using MediatR;

namespace Foodboxd.Application.Reviews.Commands;

public record CreateReviewCommand(CreateReviewRequest Request) : IRequest<ReviewDto>;
public record UpdateReviewCommand(Guid Id, UpdateReviewRequest Request) : IRequest<ReviewDto>;
public record DeleteReviewCommand(Guid Id) : IRequest<Unit>;
