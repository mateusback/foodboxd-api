using FluentValidation;
using Foodboxd.Application.Reviews.Commands;

namespace Foodboxd.Application.Reviews.Validators;

public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.Request.MenuItemId).NotEmpty();
        RuleFor(x => x.Request.Rating).InclusiveBetween(0.5m, 5.0m);
        RuleFor(x => x.Request.Body).MaximumLength(5000);
        RuleFor(x => x.Request.ConsumedOn)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)));
    }
}
