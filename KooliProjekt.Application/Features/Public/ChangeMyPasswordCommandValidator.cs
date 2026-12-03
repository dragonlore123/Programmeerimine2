using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPasswordCommandValidator : AbstractValidator<ChangeMyPasswordCommand>
    {
        public ChangeMyPasswordCommandValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("CurrentPassword is required.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("NewPassword is required.")
                .MinimumLength(8).WithMessage("NewPassword must be at least 8 characters long.")
                .NotEqual(x => x.CurrentPassword).WithMessage("NewPassword must be different from the current password.");
        }
    }
}
