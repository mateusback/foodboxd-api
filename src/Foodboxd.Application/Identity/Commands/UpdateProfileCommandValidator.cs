using FluentValidation;

namespace Foodboxd.Application.Identity.Commands;

public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.Request.DisplayName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Request.Bio).MaximumLength(500);
        RuleFor(x => x.Request.AvatarUrl).MaximumLength(500);
    }
}
