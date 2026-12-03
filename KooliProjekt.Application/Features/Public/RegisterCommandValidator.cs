using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.UserName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("UserName is required.")
                .Length(3, 25).WithMessage("UserName must be 3 to 25 characters long.")
                .Matches("^[a-zA-Z0-9._-]+$").WithMessage("UserName may contain only letters, numbers, dots, dashes and underscores.")
                .Must(userName => !dbContext.Users.Any(u => u.UserName == userName.Trim()))
                .WithMessage("This username is already taken.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.");
        }
    }
}
