using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandValidator : AbstractValidator<SaveUserCommand>
    {
        public SaveUserCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.")
                .Must(id => id == 0 || dbContext.Users.Any(u => u.Id == id))
                .WithMessage("The specified user does not exist.");

            RuleFor(x => x.UserName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("UserName is required.")
                .Length(3, 25).WithMessage("UserName must be 3 to 25 characters long.")
                .Matches("^[a-zA-Z0-9._-]+$").WithMessage("UserName may contain only letters, numbers, dots, dashes and underscores.")
                .Must((command, userName) => !dbContext.Users.Any(u => u.UserName == userName.Trim() && u.Id != command.Id))
                .WithMessage("This username is already taken.");

            RuleFor(x => x.Password)
                .NotEmpty().When(x => x.Id == 0).WithMessage("Password is required for a new user.");

            RuleFor(x => x.Password)
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
                .When(x => !string.IsNullOrEmpty(x.Password));

            // Viimast administraatorit ei saa tavakasutajaks muuta
            RuleFor(x => x.IsAdmin)
                .Must((command, isAdmin) => isAdmin ||
                    command.Id == 0 ||
                    dbContext.Users.Any(u => u.IsAdmin && u.Id != command.Id))
                .WithMessage("At least one administrator must remain.");
        }
    }
}
