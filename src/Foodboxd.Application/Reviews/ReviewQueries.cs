using Foodboxd.Application.Common.Models;
using Foodboxd.Application.Reviews.Dtos;
using MediatR;

namespace Foodboxd.Application.Reviews.Queries;

public record GetMyReviewsQuery(ReviewFilterQuery Filter) : IRequest<PagedResult<ReviewDto>>;
public record GetReviewByIdQuery(Guid Id) : IRequest<ReviewDto>;
public record GetMenuItemReviewsQuery(Guid MenuItemId, int Page = 1, int PageSize = 20) : IRequest<PagedResult<ReviewDto>>;
