using FluentValidation;

namespace Foodboxd.Application.Identity.Commands;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Request.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Request.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.Request.Username)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(30)
            .Matches("^[a-z0-9_]+$")
            .WithMessage("Username must contain only lowercase letters, numbers and underscores.");
        RuleFor(x => x.Request.DisplayName).NotEmpty().MaximumLength(100);
    }
}
