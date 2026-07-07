using FluentValidation;
using Foodboxd.Application.Catalog.Commands;

namespace Foodboxd.Application.Catalog.Validators;

public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
{
    public CreateRestaurantCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MinimumLength(2).MaximumLength(200);
        RuleFor(x => x.Request.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Description).MaximumLength(2000);
    }
}

public class CreateMenuItemCommandValidator : AbstractValidator<CreateMenuItemCommand>
{
    public CreateMenuItemCommandValidator()
    {
        RuleFor(x => x.Request.Name).NotEmpty().MinimumLength(2).MaximumLength(200);
        RuleFor(x => x.RestaurantId).NotEmpty();
    }
}
